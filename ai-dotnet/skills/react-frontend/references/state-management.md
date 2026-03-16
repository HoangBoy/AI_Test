# React State Management Convention

## Cấp độ 1: Zustand (Đơn giản, Nhẹ) — Mặc định

```tsx
// store/userStore.ts
import { create } from 'zustand';
import { devtools } from 'zustand/middleware';
import type { UserResponse } from '../types/user';

interface UserState {
  users: UserResponse[];
  selectedUser: UserResponse | null;
  isLoading: boolean;
  error: string | null;

  // Actions
  setUsers: (users: UserResponse[]) => void;
  setSelectedUser: (user: UserResponse | null) => void;
  setLoading: (loading: boolean) => void;
  setError: (error: string | null) => void;
  addUser: (user: UserResponse) => void;
  updateUser: (id: string, user: Partial<UserResponse>) => void;
  removeUser: (id: string) => void;
  reset: () => void;
}

const initialState = {
  users: [],
  selectedUser: null,
  isLoading: false,
  error: null,
};

export const useUserStore = create<UserState>()(
  devtools(
    (set) => ({
      ...initialState,

      setUsers: (users) => set({ users }, false, 'setUsers'),
      setSelectedUser: (user) => set({ selectedUser: user }, false, 'setSelectedUser'),
      setLoading: (isLoading) => set({ isLoading }, false, 'setLoading'),
      setError: (error) => set({ error }, false, 'setError'),
      addUser: (user) =>
        set((state) => ({ users: [...state.users, user] }), false, 'addUser'),
      updateUser: (id, updates) =>
        set(
          (state) => ({
            users: state.users.map((u) =>
              u.id === id ? { ...u, ...updates } : u
            ),
          }),
          false,
          'updateUser'
        ),
      removeUser: (id) =>
        set(
          (state) => ({ users: state.users.filter((u) => u.id !== id) }),
          false,
          'removeUser'
        ),
      reset: () => set(initialState, false, 'reset'),
    }),
    { name: 'UserStore' }
  )
);
```

## Cấp độ 2: TanStack Query (Server State)

```tsx
// hooks/useUsers.ts
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { userApi } from '../services/userApi';
import type { CreateUserRequest } from '../types/user';

// Query keys
export const userKeys = {
  all: ['users'] as const,
  lists: () => [...userKeys.all, 'list'] as const,
  list: (params: Record<string, unknown>) => [...userKeys.lists(), params] as const,
  details: () => [...userKeys.all, 'detail'] as const,
  detail: (id: string) => [...userKeys.details(), id] as const,
};

// Lấy danh sách users
export const useUsers = (page = 1, pageSize = 10) => {
  return useQuery({
    queryKey: userKeys.list({ page, pageSize }),
    queryFn: () => userApi.getAll(page, pageSize),
    staleTime: 5 * 60 * 1000, // 5 phút
  });
};

// Lấy user theo ID
export const useUser = (id: string) => {
  return useQuery({
    queryKey: userKeys.detail(id),
    queryFn: () => userApi.getById(id),
    enabled: !!id,
  });
};

// Tạo user mới
export const useCreateUser = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (data: CreateUserRequest) => userApi.create(data),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: userKeys.lists() });
    },
  });
};

// Xóa user
export const useDeleteUser = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (id: string) => userApi.delete(id),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: userKeys.lists() });
    },
  });
};
```

## Cấp độ 3: Redux Toolkit (Phức tạp, Enterprise)

```tsx
// store/slices/userSlice.ts
import { createSlice, createAsyncThunk, type PayloadAction } from '@reduxjs/toolkit';

export const fetchUsers = createAsyncThunk('users/fetchAll', async (_, { rejectWithValue }) => {
  try {
    return await userApi.getAll();
  } catch (error) {
    return rejectWithValue('Không thể tải dữ liệu');
  }
});

const userSlice = createSlice({
  name: 'users',
  initialState: { items: [], isLoading: false, error: null as string | null },
  reducers: {
    clearError: (state) => { state.error = null; },
  },
  extraReducers: (builder) => {
    builder
      .addCase(fetchUsers.pending, (state) => { state.isLoading = true; })
      .addCase(fetchUsers.fulfilled, (state, action) => {
        state.isLoading = false;
        state.items = action.payload.items;
      })
      .addCase(fetchUsers.rejected, (state, action) => {
        state.isLoading = false;
        state.error = action.payload as string;
      });
  },
});
```

## Quy tắc chọn State Management

| Trường hợp | Công cụ | Lý do |
|---|---|---|
| Client state đơn giản | **Zustand** | Nhẹ, ít boilerplate, dễ học |
| Server state (CRUD API) | **TanStack Query** | Auto-caching, refetching, optimistic updates |
| Client + Server phức tạp | **Zustand + TanStack Query** | Kết hợp tốt nhất |
| Enterprise, nhiều team | **Redux Toolkit** | Strict patterns, middleware, DevTools |
| State cục bộ component | **useState/useReducer** | Không cần global state |

1. **Mặc định dùng Zustand** cho client state mới
2. **TanStack Query** cho mọi API calls (thay thế manual fetch + useState)
3. **Không mix** Redux và Zustand trong cùng một dự án
4. **Tách store** theo domain (userStore, productStore, authStore)
