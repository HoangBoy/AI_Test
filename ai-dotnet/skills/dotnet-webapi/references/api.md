# API Controller Convention

## Cấu trúc Controller

```csharp
namespace MyApp.Api.Controllers;

/// <summary>
/// Controller quản lý [Resource]
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
public class ResourcesController : ControllerBase
{
    private readonly IResourceService _resourceService;
    private readonly ILogger<ResourcesController> _logger;

    public ResourcesController(
        IResourceService resourceService,
        ILogger<ResourcesController> logger)
    {
        _resourceService = resourceService;
        _logger = logger;
    }
}
```

## Quy tắc đặt tên

- **Controller**: PascalCase, số nhiều, hậu tố `Controller` (ví dụ: `UsersController`, `ProductsController`)
- **Route**: kebab-case, số nhiều (ví dụ: `/api/v1/users`, `/api/v1/product-categories`)
- **Action methods**: PascalCase, mô tả hành động (ví dụ: `GetById`, `Create`, `Update`, `Delete`)

## CRUD Actions chuẩn

### GET - Lấy danh sách (có phân trang)

```csharp
/// <summary>
/// Lấy danh sách [Resource] có phân trang
/// </summary>
[HttpGet]
[ProducesResponseType(typeof(PagedResponse<ResourceResponse>), StatusCodes.Status200OK)]
public async Task<IActionResult> GetAll([FromQuery] GetResourcesRequest request)
{
    _logger.LogInformation("Lấy danh sách resources, trang {Page}, kích thước {Size}",
        request.Page, request.PageSize);

    var result = await _resourceService.GetAllAsync(request);
    return Ok(result);
}
```

### GET - Lấy theo ID

```csharp
/// <summary>
/// Lấy [Resource] theo ID
/// </summary>
[HttpGet("{id:guid}")]
[ProducesResponseType(typeof(ResourceResponse), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
public async Task<IActionResult> GetById([FromRoute] Guid id)
{
    var result = await _resourceService.GetByIdAsync(id);
    return Ok(result);
}
```

### POST - Tạo mới

```csharp
/// <summary>
/// Tạo [Resource] mới
/// </summary>
[HttpPost]
[ProducesResponseType(typeof(ResourceResponse), StatusCodes.Status201Created)]
[ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
public async Task<IActionResult> Create([FromBody] CreateResourceRequest request)
{
    _logger.LogInformation("Tạo resource mới: {@Request}", request);

    var result = await _resourceService.CreateAsync(request);
    return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
}
```

### PUT - Cập nhật

```csharp
/// <summary>
/// Cập nhật [Resource]
/// </summary>
[HttpPut("{id:guid}")]
[ProducesResponseType(typeof(ResourceResponse), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
[ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
public async Task<IActionResult> Update(
    [FromRoute] Guid id,
    [FromBody] UpdateResourceRequest request)
{
    var result = await _resourceService.UpdateAsync(id, request);
    return Ok(result);
}
```

### DELETE - Xóa

```csharp
/// <summary>
/// Xóa [Resource]
/// </summary>
[HttpDelete("{id:guid}")]
[ProducesResponseType(StatusCodes.Status204NoContent)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
public async Task<IActionResult> Delete([FromRoute] Guid id)
{
    await _resourceService.DeleteAsync(id);
    return NoContent();
}
```

## Quy tắc chung

1. **KHÔNG chứa business logic** trong Controller - delegate cho Service
2. **LUÔN dùng async/await** cho tất cả action methods
3. **LUÔN dùng `[ApiController]`** attribute để tự động model validation
4. **LUÔN dùng `[ProducesResponseType]`** để document API
5. **LUÔN log** ở đầu mỗi action method
6. **KHÔNG trả về Entity trực tiếp** - luôn dùng Response DTO
7. **Dùng `IActionResult`** hoặc `ActionResult<T>` cho return type
8. **Dùng route constraints** cho parameters (`:guid`, `:int`, v.v.)
