# Response DTO Convention

## Response DTO Example

```csharp
namespace MyApp.Application.DTOs.Responses;

public class UserResponse
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}";
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
```

## Paged Response

```csharp
namespace MyApp.Application.DTOs.Responses;

public class PagedResponse<T>
{
    public IReadOnlyList<T> Items { get; set; } = Array.Empty<T>();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPreviousPage => Page > 1;
    public bool HasNextPage => Page < TotalPages;
}
```

## API Error Response (ProblemDetails)

```csharp
// Dùng ProblemDetails chuẩn RFC 7807
// ASP.NET Core hỗ trợ sẵn qua middleware
{
    "type": "https://httpstatuses.com/404",
    "title": "Không tìm thấy",
    "status": 404,
    "detail": "User với key '123' không tồn tại.",
    "instance": "/api/v1/users/123"
}
```

## Quy tắc Response DTO

1. **KHÔNG expose Entity** trực tiếp - luôn dùng Response DTO
2. **Computed properties** cho giá trị tính toán (ví dụ: `FullName`)
3. **Enum hiển thị dạng string** trong response (không dùng int)
4. **Dùng `PagedResponse<T>`** cho danh sách có phân trang
5. **Dùng ProblemDetails** (RFC 7807) cho error response
6. **Tên format**: `{Entity}Response` (ví dụ: `UserResponse`)
