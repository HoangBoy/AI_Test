namespace {{Namespace}}.Application.DTOs.Responses;

/// <summary>
/// Response cho {{EntityName}}
/// </summary>
public class {{EntityName}}Response
{
    /// <summary>
    /// ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Tên
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Mô tả
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Trạng thái hoạt động
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// Thời gian tạo
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Thời gian cập nhật cuối
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    // TODO: Thêm các field cần thiết cho Response
}

// ============================================================
// PagedResponse (đặt trong Application/DTOs/Responses/PagedResponse.cs)
// ============================================================

/// <summary>
/// Response có phân trang (dùng chung cho tất cả entity)
/// </summary>
/// <typeparam name="T">Kiểu dữ liệu của item</typeparam>
public class PagedResponse<T>
{
    /// <summary>
    /// Danh sách items
    /// </summary>
    public List<T> Items { get; set; } = new();

    /// <summary>
    /// Trang hiện tại
    /// </summary>
    public int Page { get; set; }

    /// <summary>
    /// Kích thước trang
    /// </summary>
    public int PageSize { get; set; }

    /// <summary>
    /// Tổng số phần tử
    /// </summary>
    public int TotalCount { get; set; }

    /// <summary>
    /// Tổng số trang
    /// </summary>
    public int TotalPages { get; set; }

    /// <summary>
    /// Có trang trước không
    /// </summary>
    public bool HasPreviousPage => Page > 1;

    /// <summary>
    /// Có trang sau không
    /// </summary>
    public bool HasNextPage => Page < TotalPages;
}
