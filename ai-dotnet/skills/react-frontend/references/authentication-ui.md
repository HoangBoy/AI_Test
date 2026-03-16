# React Authentication UI Convention

## Auth Store (Zustand)

```tsx
// store/authStore.ts
import { create } from 'zustand';
import { persist } from 'zustand/middleware';
import { apiClient } from '../services/apiClient';

interface AuthState {
  accessToken: string | null;
  user: AuthUser | null;
  isAuthenticated: boolean;

  login: (email: string, password: string) => Promise<void>;
  logout: () => void;
  refreshToken: () => Promise<void>;
}

interface AuthUser {
  id: string;
  email: string;
  name: string;
  roles: string[];
}

interface LoginResponse {
  accessToken: string;
  refreshToken: string;
  user: AuthUser;
}

export const useAuthStore = create<AuthState>()(
  persist(
    (set, get) => ({
      accessToken: null,
      user: null,
      isAuthenticated: false,

      login: async (email: string, password: string) => {
        const { data } = await apiClient.post<LoginResponse>('/auth/login', {
          email,
          password,
        });

        localStorage.setItem('accessToken', data.accessToken);
        localStorage.setItem('refreshToken', data.refreshToken);

        set({
          accessToken: data.accessToken,
          user: data.user,
          isAuthenticated: true,
        });
      },

      logout: () => {
        localStorage.removeItem('accessToken');
        localStorage.removeItem('refreshToken');
        set({
          accessToken: null,
          user: null,
          isAuthenticated: false,
        });
      },

      refreshToken: async () => {
        try {
          const refreshToken = localStorage.getItem('refreshToken');
          const { data } = await apiClient.post<LoginResponse>('/auth/refresh', {
            refreshToken,
          });
          localStorage.setItem('accessToken', data.accessToken);
          set({ accessToken: data.accessToken });
        } catch {
          get().logout();
        }
      },
    }),
    {
      name: 'auth-storage',
      partialize: (state) => ({
        accessToken: state.accessToken,
        user: state.user,
        isAuthenticated: state.isAuthenticated,
      }),
    }
  )
);
```

## Login Page

```tsx
// pages/auth/LoginPage.tsx
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { useNavigate, useLocation } from 'react-router-dom';
import { useAuthStore } from '../../store/authStore';

const loginSchema = z.object({
  email: z.string().min(1, 'Email là bắt buộc').email('Email không hợp lệ'),
  password: z.string().min(1, 'Mật khẩu là bắt buộc'),
});

type LoginFormData = z.infer<typeof loginSchema>;

export default function LoginPage() {
  const { login } = useAuthStore();
  const navigate = useNavigate();
  const location = useLocation();
  const from = (location.state as { from?: Location })?.from?.pathname || '/';

  const { register, handleSubmit, formState: { errors, isSubmitting }, setError } =
    useForm<LoginFormData>({ resolver: zodResolver(loginSchema) });

  const onSubmit = async (data: LoginFormData) => {
    try {
      await login(data.email, data.password);
      navigate(from, { replace: true });
    } catch {
      setError('root', { message: 'Email hoặc mật khẩu không đúng' });
    }
  };

  return (
    <div className="login-page">
      <h1>Đăng nhập</h1>
      <form onSubmit={handleSubmit(onSubmit)}>
        {errors.root && <div className="error">{errors.root.message}</div>}
        <input type="email" placeholder="Email" {...register('email')} />
        {errors.email && <span className="error">{errors.email.message}</span>}
        <input type="password" placeholder="Mật khẩu" {...register('password')} />
        {errors.password && <span className="error">{errors.password.message}</span>}
        <button type="submit" disabled={isSubmitting}>
          {isSubmitting ? 'Đang đăng nhập...' : 'Đăng nhập'}
        </button>
      </form>
    </div>
  );
}
```

## Protected Route

```tsx
// components/ProtectedRoute.tsx
import { Navigate, Outlet, useLocation } from 'react-router-dom';
import { useAuthStore } from '../store/authStore';

interface ProtectedRouteProps {
  roles?: string[];
}

export const ProtectedRoute: FC<ProtectedRouteProps> = ({ roles }) => {
  const { isAuthenticated, user } = useAuthStore();
  const location = useLocation();

  if (!isAuthenticated) {
    return <Navigate to="/login" state={{ from: location }} replace />;
  }

  if (roles && user && !roles.some((role) => user.roles.includes(role))) {
    return <Navigate to="/unauthorized" replace />;
  }

  return <Outlet />;
};
```

## Quy tắc Authentication

1. **JWT token lưu trong `localStorage`** (hoặc httpOnly cookie nếu SSR)
2. **Zustand + persist middleware** để duy trì auth state qua refresh
3. **Axios interceptor** tự động attach token vào mọi request
4. **Redirect sau login** về trang user đang cố truy cập (useLocation state)
5. **Role-based access** qua ProtectedRoute component
6. **Auto logout** khi nhận 401 từ API
7. **Refresh token** tự động khi access token hết hạn
