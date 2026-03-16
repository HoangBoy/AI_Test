// ============================================================
// API Service Template cho React (TypeScript + Axios)
// Pattern: Object-based API service
// ============================================================

import { apiClient } from './apiClient';
import type {
  {{EntityName}}Response,
  Create{{EntityName}}Request,
  Update{{EntityName}}Request,
  PagedResponse,
} from '../types/{{entity-name}}';

const BASE_PATH = '/{{entity-name}}';

// =============================================
// API Service
// =============================================

export const {{entity-name}}Api = {
  /**
   * Lấy danh sách {{EntityName}} có phân trang
   */
  getAll: async (page = 1, pageSize = 10): Promise<PagedResponse<{{EntityName}}Response>> => {
    const { data } = await apiClient.get<PagedResponse<{{EntityName}}Response>>(BASE_PATH, {
      params: { page, pageSize },
    });
    return data;
  },

  /**
   * Lấy {{EntityName}} theo ID
   */
  getById: async (id: string): Promise<{{EntityName}}Response> => {
    const { data } = await apiClient.get<{{EntityName}}Response>(`${BASE_PATH}/${id}`);
    return data;
  },

  /**
   * Tạo mới {{EntityName}}
   */
  create: async (request: Create{{EntityName}}Request): Promise<{{EntityName}}Response> => {
    const { data } = await apiClient.post<{{EntityName}}Response>(BASE_PATH, request);
    return data;
  },

  /**
   * Cập nhật {{EntityName}}
   */
  update: async (id: string, request: Update{{EntityName}}Request): Promise<{{EntityName}}Response> => {
    const { data } = await apiClient.put<{{EntityName}}Response>(`${BASE_PATH}/${id}`, request);
    return data;
  },

  /**
   * Xóa {{EntityName}}
   */
  delete: async (id: string): Promise<void> => {
    await apiClient.delete(`${BASE_PATH}/${id}`);
  },
};

// ============================================================
// Đăng ký trong types/{{entity-name}}.ts:
// ============================================================
//
// export interface {{EntityName}}Response {
//   id: string;
//   name: string;
//   description?: string;
//   isActive: boolean;
//   createdAt: string;
//   updatedAt?: string;
// }
//
// export interface Create{{EntityName}}Request {
//   name: string;
//   description?: string;
// }
//
// export interface Update{{EntityName}}Request {
//   name: string;
//   description?: string;
//   isActive: boolean;
// }
