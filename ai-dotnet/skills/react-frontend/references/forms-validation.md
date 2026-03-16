# React Forms & Validation Convention (React Hook Form + Zod)

## Form cơ bản với React Hook Form + Zod

```tsx
// CreateUserForm.tsx
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';

// Schema validation với Zod
const createUserSchema = z.object({
  name: z
    .string()
    .min(1, 'Tên là bắt buộc')
    .max(200, 'Tên không được vượt quá 200 ký tự'),
  email: z
    .string()
    .min(1, 'Email là bắt buộc')
    .email('Email không hợp lệ'),
  description: z
    .string()
    .max(2000, 'Mô tả không được vượt quá 2000 ký tự')
    .optional(),
  role: z.enum(['admin', 'user', 'editor'], {
    errorMap: () => ({ message: 'Vui lòng chọn vai trò' }),
  }),
});

type CreateUserFormData = z.infer<typeof createUserSchema>;

interface CreateUserFormProps {
  onSubmit: (data: CreateUserFormData) => Promise<void>;
  isLoading?: boolean;
}

export const CreateUserForm: FC<CreateUserFormProps> = ({ onSubmit, isLoading }) => {
  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
    reset,
  } = useForm<CreateUserFormData>({
    resolver: zodResolver(createUserSchema),
    defaultValues: {
      name: '',
      email: '',
      description: '',
      role: 'user',
    },
  });

  const handleFormSubmit = async (data: CreateUserFormData) => {
    await onSubmit(data);
    reset();
  };

  return (
    <form onSubmit={handleSubmit(handleFormSubmit)} noValidate>
      <div className="form-group">
        <label htmlFor="name">Tên *</label>
        <input id="name" type="text" {...register('name')} />
        {errors.name && <span className="error">{errors.name.message}</span>}
      </div>

      <div className="form-group">
        <label htmlFor="email">Email *</label>
        <input id="email" type="email" {...register('email')} />
        {errors.email && <span className="error">{errors.email.message}</span>}
      </div>

      <div className="form-group">
        <label htmlFor="description">Mô tả</label>
        <textarea id="description" {...register('description')} />
        {errors.description && (
          <span className="error">{errors.description.message}</span>
        )}
      </div>

      <div className="form-group">
        <label htmlFor="role">Vai trò *</label>
        <select id="role" {...register('role')}>
          <option value="">-- Chọn vai trò --</option>
          <option value="admin">Quản trị viên</option>
          <option value="user">Người dùng</option>
          <option value="editor">Biên tập viên</option>
        </select>
        {errors.role && <span className="error">{errors.role.message}</span>}
      </div>

      <button type="submit" disabled={isSubmitting || isLoading}>
        {isSubmitting ? 'Đang xử lý...' : 'Tạo mới'}
      </button>
    </form>
  );
};
```

## Edit Form (pre-populated)

```tsx
// EditUserForm.tsx
import { useEffect } from 'react';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';

interface EditUserFormProps {
  initialData: UserResponse;
  onSubmit: (data: UpdateUserFormData) => Promise<void>;
}

export const EditUserForm: FC<EditUserFormProps> = ({ initialData, onSubmit }) => {
  const { register, handleSubmit, reset, formState: { errors } } = useForm<UpdateUserFormData>({
    resolver: zodResolver(updateUserSchema),
  });

  // Pre-populate form khi có data
  useEffect(() => {
    reset({
      name: initialData.name,
      email: initialData.email,
      description: initialData.description ?? '',
    });
  }, [initialData, reset]);

  return (
    <form onSubmit={handleSubmit(onSubmit)}>
      {/* ... same fields as CreateUserForm */}
      <button type="submit">Cập nhật</button>
    </form>
  );
};
```

## Quy tắc Forms

1. **React Hook Form** cho tất cả forms (performance tốt, uncontrolled components)
2. **Zod** cho schema validation (type-safe, composable)
3. **zodResolver** để kết nối Zod schemas với React Hook Form
4. **Error messages bằng tiếng Việt**
5. **`noValidate`** trên `<form>` tag (để Zod xử lý validation)
6. **Loading state** disable submit button khi đang xử lý
7. **`reset()`** sau khi submit thành công
8. **Tách schema** ra file riêng nếu dùng chung (schemas/userSchema.ts)
