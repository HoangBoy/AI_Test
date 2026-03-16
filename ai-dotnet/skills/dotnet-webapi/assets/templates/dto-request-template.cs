using System.ComponentModel.DataAnnotations;

namespace {{Namespace}}.Application.DTOs.Requests;

/// <summary>
/// Request tạo mới {{EntityName}}
/// </summary>
public class Create{{EntityName}}Request
{
    /// <summary>
    /// Tên {{EntityName}} (bắt buộc)
    /// </summary>
    [Required(ErrorMessage = "Tên là bắt buộc")]
    [StringLength(200, ErrorMessage = "Tên không được vượt quá 200 ký tự")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Mô tả (tùy chọn)
    /// </summary>
    [StringLength(2000, ErrorMessage = "Mô tả không được vượt quá 2000 ký tự")]
    public string? Description { get; set; }

    // TODO: Thêm các field cần thiết cho Create request
}

/// <summary>
/// Request cập nhật {{EntityName}}
/// </summary>
public class Update{{EntityName}}Request
{
    /// <summary>
    /// Tên {{EntityName}} (bắt buộc)
    /// </summary>
    [Required(ErrorMessage = "Tên là bắt buộc")]
    [StringLength(200, ErrorMessage = "Tên không được vượt quá 200 ký tự")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Mô tả (tùy chọn)
    /// </summary>
    [StringLength(2000, ErrorMessage = "Mô tả không được vượt quá 2000 ký tự")]
    public string? Description { get; set; }

    /// <summary>
    /// Trạng thái hoạt động
    /// </summary>
    public bool IsActive { get; set; } = true;

    // TODO: Thêm các field cần thiết cho Update request
}

/// <summary>
/// Request lấy danh sách {{EntityName}} có phân trang
/// </summary>
public class Get{{EntityName}}ListRequest
{
    /// <summary>
    /// Số trang (mặc định: 1)
    /// </summary>
    public int Page { get; set; } = 1;

    /// <summary>
    /// Số phần tử mỗi trang (mặc định: 10)
    /// </summary>
    public int PageSize { get; set; } = 10;

    /// <summary>
    /// Từ khóa tìm kiếm
    /// </summary>
    public string? SearchTerm { get; set; }

    /// <summary>
    /// Sắp xếp theo field
    /// </summary>
    public string? SortBy { get; set; }

    /// <summary>
    /// Chiều sắp xếp (asc/desc)
    /// </summary>
    public string SortDirection { get; set; } = "desc";
}
