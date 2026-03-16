# React Project Structure Convention

## Cấu trúc thư mục chuẩn

```text
client/
├── public/
│   ├── favicon.ico
│   └── logo.svg
├── src/
│   ├── components/          # Shared/reusable components
│   │   ├── ui/              # UI primitives (Button, Input, Modal, Table)
│   │   │   ├── Button.tsx
│   │   │   ├── Button.module.css
│   │   │   ├── Input.tsx
│   │   │   ├── Modal.tsx
│   │   │   └── index.ts     # Barrel export
│   │   ├── layout/          # Layout components
│   │   │   ├── Sidebar.tsx
│   │   │   ├── Header.tsx
│   │   │   └── Footer.tsx
│   │   ├── ErrorBoundary.tsx
│   │   ├── LoadingSpinner.tsx
│   │   ├── ProtectedRoute.tsx
│   │   └── Pagination.tsx
│   ├── pages/               # Route-level components (1 folder per domain)
│   │   ├── auth/
│   │   │   ├── LoginPage.tsx
│   │   │   └── RegisterPage.tsx
│   │   ├── users/
│   │   │   ├── UserListPage.tsx
│   │   │   ├── UserDetailPage.tsx
│   │   │   └── UserFormPage.tsx
│   │   ├── dashboard/
│   │   │   └── DashboardPage.tsx
│   │   └── NotFoundPage.tsx
│   ├── hooks/               # Custom hooks
│   │   ├── useAuth.ts
│   │   ├── useUsers.ts
│   │   ├── useDebounce.ts
│   │   └── usePagination.ts
│   ├── services/            # API services
│   │   ├── apiClient.ts     # Axios instance + interceptors
│   │   ├── userApi.ts
│   │   └── authApi.ts
│   ├── store/               # State management (Zustand)
│   │   ├── authStore.ts
│   │   ├── userStore.ts
│   │   └── uiStore.ts
│   ├── types/               # TypeScript types & interfaces
│   │   ├── user.ts
│   │   ├── auth.ts
│   │   └── common.ts
│   ├── schemas/             # Zod validation schemas
│   │   ├── userSchema.ts
│   │   └── authSchema.ts
│   ├── layouts/             # Layout wrappers
│   │   ├── MainLayout.tsx
│   │   └── AuthLayout.tsx
│   ├── styles/              # Global styles
│   │   ├── global.css
│   │   └── variables.css
│   ├── utils/               # Utility functions
│   │   ├── formatDate.ts
│   │   ├── formatCurrency.ts
│   │   └── cn.ts            # className merger
│   ├── constants/           # App constants
│   │   └── routes.ts
│   ├── App.tsx              # Root component + Router
│   ├── main.tsx             # Entry point
│   └── vite-env.d.ts
├── .env                     # Environment variables
├── .env.example
├── .eslintrc.cjs
├── .prettierrc
├── index.html
├── package.json
├── tsconfig.json
├── tsconfig.node.json
└── vite.config.ts
```

## Barrel Exports (index.ts)

```tsx
// components/ui/index.ts
export { Button } from './Button';
export { Input } from './Input';
export { Modal } from './Modal';
export { Table } from './Table';

// Sử dụng:
import { Button, Input, Modal } from '@/components/ui';
```

## Vite Config

```tsx
// vite.config.ts
import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';
import path from 'path';

export default defineConfig({
  plugins: [react()],
  resolve: {
    alias: {
      '@': path.resolve(__dirname, './src'),
    },
  },
  server: {
    port: 3000,
    proxy: {
      '/api': {
        target: 'https://localhost:5000',
        changeOrigin: true,
        secure: false,
      },
    },
  },
});
```

## Quy tắc cấu trúc

1. **Flat structure** trong mỗi folder (không nest quá 2 cấp)
2. **Domain-based pages** folder (pages/users/, pages/products/)
3. **Barrel exports** (index.ts) cho components/ui
4. **Path alias `@/`** trỏ về `src/` (cấu hình trong vite.config.ts + tsconfig.json)
5. **Tách types, schemas, services** ra folders riêng
6. **Constants** cho routes, API paths, enum values
7. **Utils** chỉ chứa pure functions (không side effects)
8. **Mỗi file export 1 component/function chính** (Single Responsibility)
