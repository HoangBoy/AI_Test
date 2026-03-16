# Request DTO Convention

## Request DTO Example

```csharp
namespace MyApp.Application.DTOs.Requests;

public class CreateUserRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
}

public class UpdateUserRequest
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? PhoneNumber { get; set; }
}

public class GetUsersRequest
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? Search { get; set; }
    public string? SortBy { get; set; }
    public bool SortDescending { get; set; }
}
```

## Quy tắc Request DTO

1. **Mỗi action** có Request DTO riêng (Create, Update, Get, Delete)
2. **KHÔNG chia sẻ** Request DTO giữa các action khác nhau
3. **Khởi tạo string** với `string.Empty` cho required fields
4. **Dùng nullable** (`?`) cho optional fields
5. **Tên format**: `{Action}{Entity}Request` (ví dụ: `CreateUserRequest`)
6. **KHÔNG chứa logic** trong DTO
7. **Pagination defaults**: Page = 1, PageSize = 20
