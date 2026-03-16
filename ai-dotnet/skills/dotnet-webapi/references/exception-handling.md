# Exception Handling Convention

## Global Exception Handler Middleware

```csharp
namespace MyApp.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, title, detail) = exception switch
        {
            NotFoundException ex => (StatusCodes.Status404NotFound,
                "Không tìm thấy", ex.Message),
            BadRequestException ex => (StatusCodes.Status400BadRequest,
                "Yêu cầu không hợp lệ", ex.Message),
            ConflictException ex => (StatusCodes.Status409Conflict,
                "Xung đột dữ liệu", ex.Message),
            UnauthorizedException ex => (StatusCodes.Status401Unauthorized,
                "Không xác thực", ex.Message),
            ForbiddenException ex => (StatusCodes.Status403Forbidden,
                "Không có quyền", ex.Message),
            ValidationException ex => (StatusCodes.Status422UnprocessableEntity,
                "Lỗi xác thực", ex.Message),
            _ => (StatusCodes.Status500InternalServerError,
                "Lỗi hệ thống", "Đã xảy ra lỗi không mong đợi")
        };

        _logger.LogError(exception,
            "Lỗi xử lý request {Method} {Path}: {Message}",
            context.Request.Method, context.Request.Path, exception.Message);

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path,
            Type = $"https://httpstatuses.com/{statusCode}"
        };

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/problem+json";
        await context.Response.WriteAsJsonAsync(problemDetails);
    }
}
```

## Custom Exception Classes

```csharp
namespace MyApp.Domain.Exceptions;

public abstract class AppException : Exception
{
    protected AppException(string message) : base(message) { }
    protected AppException(string message, Exception innerException)
        : base(message, innerException) { }
}

public class NotFoundException : AppException
{
    public NotFoundException(string entityName, object key)
        : base($"{entityName} với key '{key}' không tồn tại.") { }
}

public class BadRequestException : AppException
{
    public BadRequestException(string message) : base(message) { }
}

public class ConflictException : AppException
{
    public ConflictException(string message) : base(message) { }
}

public class UnauthorizedException : AppException
{
    public UnauthorizedException(string message = "Yêu cầu xác thực.")
        : base(message) { }
}

public class ForbiddenException : AppException
{
    public ForbiddenException(string message = "Không có quyền truy cập.")
        : base(message) { }
}

public class ValidationException : AppException
{
    public IDictionary<string, string[]> Errors { get; }

    public ValidationException(IDictionary<string, string[]> errors)
        : base("Một hoặc nhiều lỗi xác thực đã xảy ra.")
    {
        Errors = errors;
    }
}
```

## Quy tắc

1. **LUÔN** dùng Global Exception Handler Middleware
2. **KHÔNG** try/catch trong Controller (để middleware xử lý)
3. **Throw domain exceptions** trong Service layer khi cần
4. **LUÔN** log exception trước khi trả response
5. **Dùng ProblemDetails** (RFC 7807) cho error response format
6. **KHÔNG** trả exception details cho production (chỉ message chung)
