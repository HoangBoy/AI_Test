# React Routing Convention (React Router v6+)

## Cấu hình Routes

```tsx
// App.tsx
import { BrowserRouter, Routes, Route } from 'react-router-dom';
import { MainLayout } from './layouts/MainLayout';
import { AuthLayout } from './layouts/AuthLayout';
import { ProtectedRoute } from './components/ProtectedRoute';

// Lazy loading pages
const HomePage = lazy(() => import('./pages/HomePage'));
const UserListPage = lazy(() => import('./pages/users/UserListPage'));
const UserDetailPage = lazy(() => import('./pages/users/UserDetailPage'));
const UserFormPage = lazy(() => import('./pages/users/UserFormPage'));
const LoginPage = lazy(() => import('./pages/auth/LoginPage'));
const NotFoundPage = lazy(() => import('./pages/NotFoundPage'));

export const App: FC = () => {
  return (
    <BrowserRouter>
      <Suspense fallback={<div>Đang tải...</div>}>
        <Routes>
          {/* Public routes */}
          <Route element={<AuthLayout />}>
            <Route path="/login" element={<LoginPage />} />
          </Route>

          {/* Protected routes */}
          <Route element={<ProtectedRoute />}>
            <Route element={<MainLayout />}>
              <Route path="/" element={<HomePage />} />
              <Route path="/users" element={<UserListPage />} />
              <Route path="/users/:id" element={<UserDetailPage />} />
              <Route path="/users/new" element={<UserFormPage />} />
              <Route path="/users/:id/edit" element={<UserFormPage />} />
            </Route>
          </Route>

          {/* 404 */}
          <Route path="*" element={<NotFoundPage />} />
        </Routes>
      </Suspense>
    </BrowserRouter>
  );
};
```

## Route Parameters

```tsx
// UserDetailPage.tsx
import { useParams, useNavigate } from 'react-router-dom';

export const UserDetailPage: FC = () => {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();

  const handleEdit = () => {
    navigate(`/users/${id}/edit`);
  };

  const handleBack = () => {
    navigate(-1); // hoặc navigate('/users')
  };

  return (
    <div>
      <button onClick={handleBack}>← Quay lại</button>
      <h1>Chi tiết User: {id}</h1>
      <button onClick={handleEdit}>Chỉnh sửa</button>
    </div>
  );
};
```

## Protected Route Component

```tsx
// ProtectedRoute.tsx
import { Navigate, Outlet, useLocation } from 'react-router-dom';
import { useAuthStore } from '../store/authStore';

export const ProtectedRoute: FC = () => {
  const { isAuthenticated } = useAuthStore();
  const location = useLocation();

  if (!isAuthenticated) {
    return <Navigate to="/login" state={{ from: location }} replace />;
  }

  return <Outlet />;
};
```

## Quy tắc Routing

1. **Lazy loading** cho tất cả pages (giảm bundle size)
2. **Nested routes** với `<Outlet />` cho layouts
3. **Protected routes** wrap bằng auth check component
4. **URL params** dùng `useParams()` với TypeScript generics
5. **Navigation** dùng `useNavigate()` hook, không dùng `<a>` tags
6. **404 handling** với catch-all route `path="*"`
7. **Cấu trúc folder pages/**: Mỗi domain một sub-folder (pages/users/, pages/products/)
