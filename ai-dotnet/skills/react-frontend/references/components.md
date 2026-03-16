# React Components Convention

## Cấu trúc Component cơ bản

```tsx
// UserCard.tsx
import { type FC } from 'react';
import styles from './UserCard.module.css';

interface UserCardProps {
  name: string;
  email: string;
  avatar?: string;
  onEdit?: (id: string) => void;
  onDelete?: (id: string) => void;
  children?: React.ReactNode;
}

export const UserCard: FC<UserCardProps> = ({
  name,
  email,
  avatar,
  onEdit,
  onDelete,
  children,
}) => {
  return (
    <div className={styles.card}>
      <div className={styles.header}>
        {avatar && <img src={avatar} alt={name} className={styles.avatar} />}
        <h3>{name}</h3>
      </div>
      <p className={styles.email}>{email}</p>
      {children}
      <div className={styles.actions}>
        {onEdit && <button onClick={() => onEdit(name)}>Chỉnh sửa</button>}
        {onDelete && <button onClick={() => onDelete(name)}>Xóa</button>}
      </div>
    </div>
  );
};
```

## Component với State và Effects

```tsx
// UserList.tsx
import { useState, useEffect, useCallback } from 'react';
import { UserCard } from '../components/UserCard';
import { useUserService } from '../services/userService';
import type { UserResponse } from '../types/user';

export const UserList: FC = () => {
  const [users, setUsers] = useState<UserResponse[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const userService = useUserService();

  const fetchUsers = useCallback(async () => {
    try {
      setIsLoading(true);
      setError(null);
      const data = await userService.getAll();
      setUsers(data.items);
    } catch (err) {
      setError('Không thể tải dữ liệu');
    } finally {
      setIsLoading(false);
    }
  }, [userService]);

  useEffect(() => {
    fetchUsers();
  }, [fetchUsers]);

  if (isLoading) return <div className="spinner">Đang tải...</div>;
  if (error) return <div className="error">{error}</div>;
  if (users.length === 0) return <div className="empty">Chưa có dữ liệu</div>;

  return (
    <div className="user-list">
      {users.map((user) => (
        <UserCard key={user.id} name={user.name} email={user.email} />
      ))}
    </div>
  );
};
```

## Quy tắc Components

1. **Một component = Một file .tsx** (+ optional .module.css)
2. **Luôn dùng TypeScript interfaces** cho props (không dùng `any`)
3. **Functional components only** - không dùng class components
4. **Named exports** thay vì default exports
5. **Props destructuring** trong function signature
6. **Component naming**: PascalCase, khớp với tên file
7. **Custom hooks** cho logic tái sử dụng (prefix `use`)
8. **Tách UI và Logic**: Dùng custom hooks để tách business logic khỏi UI
9. **Memoization**: Dùng `React.memo`, `useMemo`, `useCallback` khi cần thiết
10. **Error Boundaries**: Wrap components với Error Boundary cho error handling
