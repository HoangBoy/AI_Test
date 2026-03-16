using {{Namespace}}.Domain.Common;

namespace {{Namespace}}.Domain.Entities;

/// <summary>
/// Entity {{EntityName}}
/// </summary>
public class {{EntityName}} : BaseEntity
{
    /// <summary>
    /// Tên {{EntityName}}
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Mô tả
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Trạng thái hoạt động
    /// </summary>
    public bool IsActive { get; set; } = true;

    // TODO: Thêm các property cần thiết cho {{EntityName}}
}

// ============================================================
// BaseEntity (đặt trong Domain/Common/BaseEntity.cs)
// ============================================================

namespace {{Namespace}}.Domain.Common;

/// <summary>
/// Base entity chung cho tất cả entities
/// </summary>
public abstract class BaseEntity
{
    /// <summary>
    /// Khóa chính
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Thời gian tạo (UTC)
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Người tạo
    /// </summary>
    public string? CreatedBy { get; set; }

    /// <summary>
    /// Thời gian cập nhật cuối (UTC)
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// Người cập nhật cuối
    /// </summary>
    public string? UpdatedBy { get; set; }

    /// <summary>
    /// Đánh dấu xóa mềm
    /// </summary>
    public bool IsDeleted { get; set; }

    /// <summary>
    /// Thời gian xóa (UTC)
    /// </summary>
    public DateTime? DeletedAt { get; set; }
}
