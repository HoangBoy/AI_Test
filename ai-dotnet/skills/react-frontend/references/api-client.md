# React API Client Convention (Axios)

## Cấu hình Axios Instance

```tsx
// services/apiClient.ts
import axios, { type AxiosInstance, type AxiosError, type InternalAxiosRequestConfig } from 'axios';

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || 'https://localhost:5000';

export const apiClient: AxiosInstance = axios.create({
  baseURL: `${API_BASE_URL}/api`,
  timeout: 30000,
  headers: {
    'Content-Type': 'application/json',
  },
});

// Request interceptor - Tự động attach JWT token
apiClient.interceptors.request.use(
  (config: InternalAxiosRequestConfig) => {
    const token = localStorage.getItem('accessToken');
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
  },
  (error) => Promise.reject(error)
);

// Response interceptor - Xử lý lỗi chung
apiClient.interceptors.response.use(
  (response) => response,
  async (error: AxiosError<ApiError>) => {
    if (error.response?.status === 401) {
      // Token hết hạn → refresh hoặc redirect login
      localStorage.removeItem('accessToken');
      window.location.href = '/login';
    }
    return Promise.reject(error);
  }
);
```

## API Service Pattern

```tsx
// services/userApi.ts
import { apiClient } from './apiClient';
import type {
  UserResponse,
  CreateUserRequest,
  UpdateUserRequest,
  PagedResponse,
} from '../types/user';

const BASE_PATH = '/users';

export const userApi = {
  getAll: async (page = 1, pageSize = 10): Promise<PagedResponse<UserResponse>> => {
    const { data } = await apiClient.get<PagedResponse<UserResponse>>(BASE_PATH, {
      params: { page, pageSize },
    });
    return data;
  },

  getById: async (id: string): Promise<UserResponse> => {
    const { data } = await apiClient.get<UserResponse>(`${BASE_PATH}/${id}`);
    return data;
  },

  create: async (request: CreateUserRequest): Promise<UserResponse> => {
    const { data } = await apiClient.post<UserResponse>(BASE_PATH, request);
    return data;
  },

  update: async (id: string, request: UpdateUserRequest): Promise<UserResponse> => {
    const { data } = await apiClient.put<UserResponse>(`${BASE_PATH}/${id}`, request);
    return data;
  },

  delete: async (id: string): Promise<void> => {
    await apiClient.delete(`${BASE_PATH}/${id}`);
  },
};
```

## Types (TypeScript)

```tsx
// types/user.ts
export interface UserResponse {
  id: string;
  name: string;
  email: string;
  description?: string;
  isActive: boolean;
  createdAt: string;
  updatedAt?: string;
}

export interface CreateUserRequest {
  name: string;
  email: string;
  description?: string;
}

export interface UpdateUserRequest {
  name: string;
  email: string;
  description?: string;
  isActive: boolean;
}

// types/common.ts
export interface PagedResponse<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

export interface ApiError {
  status: number;
  title: string;
  detail: string;
  traceId?: string;
  errors?: Record<string, string[]>;
}
```

## Error Handling trong Component

```tsx
// Kết hợp với TanStack Query
const { data, isLoading, error } = useUsers(page, pageSize);

if (isLoading) return <LoadingSpinner />;
if (error) return <ErrorMessage message="Không thể tải dữ liệu" onRetry={refetch} />;
```

## Quy tắc API Client

1. **Một Axios instance duy nhất** (`apiClient.ts`)
2. **Interceptors** cho auth token và error handling
3. **Mỗi domain một API service file** (userApi.ts, productApi.ts)
4. **TypeScript generics** cho type-safe responses
5. **Environment variables** cho API base URL (`VITE_API_BASE_URL`)
6. **Không dùng `any`** — luôn define interface cho request/response
7. **Error handling** tập trung qua interceptor, chi tiết qua try/catch
