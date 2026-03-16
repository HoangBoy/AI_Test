// ============================================================
// Custom Hook Template cho React (TypeScript)
// Pattern: Hook với TanStack Query cho data fetching
// ============================================================

import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { {{entity-name}}Api } from '../services/{{entity-name}}Api';
import type {
  {{EntityName}}Response,
  Create{{EntityName}}Request,
  Update{{EntityName}}Request,
  PagedResponse,
} from '../types/{{entity-name}}';

// =============================================
// Query Keys (type-safe)
// =============================================

export const {{entity-name}}Keys = {
  all: ['{{entity-name}}s'] as const,
  lists: () => [...{{entity-name}}Keys.all, 'list'] as const,
  list: (params: { page: number; pageSize: number }) =>
    [...{{entity-name}}Keys.lists(), params] as const,
  details: () => [...{{entity-name}}Keys.all, 'detail'] as const,
  detail: (id: string) => [...{{entity-name}}Keys.details(), id] as const,
};

// =============================================
// Query Hooks
// =============================================

/**
 * Hook lấy danh sách {{EntityName}} có phân trang
 */
export const use{{EntityName}}List = (page = 1, pageSize = 10) => {
  return useQuery({
    queryKey: {{entity-name}}Keys.list({ page, pageSize }),
    queryFn: () => {{entity-name}}Api.getAll(page, pageSize),
    staleTime: 5 * 60 * 1000, // Cache 5 phút
    placeholderData: (previousData) => previousData, // Giữ data cũ khi đang fetch trang mới
  });
};

/**
 * Hook lấy {{EntityName}} theo ID
 */
export const use{{EntityName}}Detail = (id: string) => {
  return useQuery({
    queryKey: {{entity-name}}Keys.detail(id),
    queryFn: () => {{entity-name}}Api.getById(id),
    enabled: !!id, // Chỉ fetch khi có id
  });
};

// =============================================
// Mutation Hooks
// =============================================

/**
 * Hook tạo mới {{EntityName}}
 */
export const useCreate{{EntityName}} = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (data: Create{{EntityName}}Request) => {{entity-name}}Api.create(data),
    onSuccess: () => {
      // Invalidate list cache để refetch
      queryClient.invalidateQueries({ queryKey: {{entity-name}}Keys.lists() });
    },
  });
};

/**
 * Hook cập nhật {{EntityName}}
 */
export const useUpdate{{EntityName}} = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, data }: { id: string; data: Update{{EntityName}}Request }) =>
      {{entity-name}}Api.update(id, data),
    onSuccess: (_, { id }) => {
      queryClient.invalidateQueries({ queryKey: {{entity-name}}Keys.lists() });
      queryClient.invalidateQueries({ queryKey: {{entity-name}}Keys.detail(id) });
    },
  });
};

/**
 * Hook xóa {{EntityName}}
 */
export const useDelete{{EntityName}} = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (id: string) => {{entity-name}}Api.delete(id),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: {{entity-name}}Keys.lists() });
    },
  });
};
