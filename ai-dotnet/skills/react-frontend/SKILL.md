---
name: react-frontend
description: Phát triển giao diện React JS (TypeScript) với Vite, bao gồm Components, Pages, Routing (React Router), State Management (Zustand/Redux Toolkit), Forms & Validation (React Hook Form + Zod), API Client (Axios), Authentication UI và Styling (CSS Modules/Tailwind).
version: 1.0.0
references:
  - references/components.md
  - references/routing.md
  - references/forms-validation.md
  - references/state-management.md
  - references/api-client.md
  - references/authentication-ui.md
  - references/styling.md
  - references/project-structure.md
assets:
  - assets/templates/component-template.tsx
  - assets/templates/page-template.tsx
  - assets/templates/layout-template.tsx
  - assets/templates/service-template.ts
  - assets/templates/hook-template.ts
  - assets/templates/store-template.ts
---

# React Frontend - Analyze & Code Generation

## Khi nào sử dụng Skill này

- Tạo React Components, Pages, hoặc Layouts mới
- Implement API calls từ React đến ASP.NET Core Web API
- Thiết lập State Management (Zustand, Redux Toolkit, React Query)
- Tạo Forms với validation (React Hook Form + Zod)
- Cấu hình Authentication UI (JWT flow, Protected Routes)
- Setup routing với React Router
- Cấu hình styling (CSS Modules, Tailwind CSS)

## Quy trình áp dụng

1. **Đọc references**: Nạp các tài liệu liên quan trong `references/`
2. **Xác định pattern**: Component, Page, Form, hay API Service?
3. **Áp dụng template**: Dùng template tương ứng trong `assets/templates/`
4. **Validate**: Kiểm tra TypeScript strict mode, hooks rules, naming conventions

## Code Templates

- `component-template.tsx` - React functional component với TypeScript
- `page-template.tsx` - Page component với routing
- `layout-template.tsx` - Layout component với Outlet
- `service-template.ts` - API service với Axios
- `hook-template.ts` - Custom hook pattern
- `store-template.ts` - Zustand store pattern

## Tech Stack

| Package | Mục đích | Version |
|---------|----------|---------|
| React | UI Library | 18+ |
| TypeScript | Type Safety | 5+ |
| Vite | Build Tool | 5+ |
| React Router | Routing | 6+ |
| Zustand | State Management (nhẹ) | 4+ |
| Redux Toolkit | State Management (phức tạp) | 2+ |
| React Query (TanStack Query) | Server State | 5+ |
| Axios | HTTP Client | 1+ |
| React Hook Form | Form Management | 7+ |
| Zod | Schema Validation | 3+ |
| Tailwind CSS | Utility-first CSS | 3+ |
