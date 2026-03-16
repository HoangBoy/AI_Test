// ============================================================
// Page Template cho React (TypeScript)
// Pattern: Page component với data fetching + CRUD
// ============================================================

import { useState, useEffect, useCallback, type FC } from 'react';
import { useNavigate } from 'react-router-dom';
import { {{entity-name}}Api } from '../../services/{{entity-name}}Api';
import { {{EntityName}}Card } from '../../components/{{EntityName}}Card';
import { Pagination } from '../../components/ui/Pagination';
import { LoadingSpinner } from '../../components/LoadingSpinner';
import type { {{EntityName}}Response, PagedResponse } from '../../types/{{entity-name}}';

// =============================================
// Page Component
// =============================================

const {{EntityName}}ListPage: FC = () => {
  const navigate = useNavigate();

  // State
  const [data, setData] = useState<PagedResponse<{{EntityName}}Response> | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [currentPage, setCurrentPage] = useState(1);
  const pageSize = 10;

  // =============================================
  // Data Fetching
  // =============================================

  const fetchData = useCallback(async () => {
    try {
      setIsLoading(true);
      setError(null);
      const response = await {{entity-name}}Api.getAll(currentPage, pageSize);
      setData(response);
    } catch (err) {
      console.error('Lỗi khi tải danh sách {{EntityName}}:', err);
      setError('Không thể tải dữ liệu. Vui lòng thử lại.');
    } finally {
      setIsLoading(false);
    }
  }, [currentPage]);

  useEffect(() => {
    fetchData();
  }, [fetchData]);

  // =============================================
  // Event Handlers
  // =============================================

  const handleCreate = () => {
    navigate('/{{entity-name}}/new');
  };

  const handleEdit = (id: string) => {
    navigate(`/{{entity-name}}/${id}/edit`);
  };

  const handleDelete = async (id: string) => {
    if (!window.confirm('Bạn có chắc chắn muốn xóa?')) return;

    try {
      await {{entity-name}}Api.delete(id);
      await fetchData(); // Refresh list
    } catch (err) {
      console.error('Lỗi khi xóa {{EntityName}}:', err);
      setError('Không thể xóa. Vui lòng thử lại.');
    }
  };

  const handlePageChange = (page: number) => {
    setCurrentPage(page);
  };

  // =============================================
  // Render
  // =============================================

  return (
    <div className="container">
      {/* Header */}
      <div className="page-header">
        <h1>Quản lý {{EntityName}}</h1>
        <button className="btn btn-primary" onClick={handleCreate}>
          + Thêm mới
        </button>
      </div>

      {/* Content */}
      {isLoading && <LoadingSpinner />}

      {error && (
        <div className="alert alert-danger">
          <strong>Lỗi:</strong> {error}
          <button className="btn-link" onClick={fetchData}>
            Thử lại
          </button>
        </div>
      )}

      {!isLoading && !error && data && (
        <>
          {data.items.length === 0 ? (
            <div className="alert alert-info">
              Chưa có dữ liệu. Nhấn <strong>"Thêm mới"</strong> để bắt đầu.
            </div>
          ) : (
            <>
              {/* Table */}
              <table className="table">
                <thead>
                  <tr>
                    <th>Tên</th>
                    <th>Mô tả</th>
                    <th>Trạng thái</th>
                    <th>Ngày tạo</th>
                    <th className="text-end">Hành động</th>
                  </tr>
                </thead>
                <tbody>
                  {data.items.map((item) => (
                    <tr key={item.id}>
                      <td>{item.name}</td>
                      <td>{item.description ?? '—'}</td>
                      <td>
                        <span className={`badge ${item.isActive ? 'badge-success' : 'badge-secondary'}`}>
                          {item.isActive ? 'Hoạt động' : 'Ngừng'}
                        </span>
                      </td>
                      <td>{new Date(item.createdAt).toLocaleDateString('vi-VN')}</td>
                      <td className="text-end">
                        <button className="btn btn-sm btn-outline" onClick={() => handleEdit(item.id)}>
                          Sửa
                        </button>
                        <button className="btn btn-sm btn-danger" onClick={() => handleDelete(item.id)}>
                          Xóa
                        </button>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>

              {/* Pagination */}
              {data.totalPages > 1 && (
                <Pagination
                  currentPage={currentPage}
                  totalPages={data.totalPages}
                  onPageChange={handlePageChange}
                />
              )}
            </>
          )}
        </>
      )}
    </div>
  );
};

export default {{EntityName}}ListPage;
