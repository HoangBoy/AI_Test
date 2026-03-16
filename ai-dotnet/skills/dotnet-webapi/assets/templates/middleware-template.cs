using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using {{Namespace}}.Domain.Exceptions;

namespace {{Namespace}}.Api.Middleware;

/// <summary>
/// Global Exception Handling Middleware
/// Xử lý tất cả exceptions và trả về ProblemDetails theo RFC 7807
/// </summary>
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
        var (statusCode, title) = exception switch
        {
            NotFoundException => (HttpStatusCode.NotFound, "Không tìm thấy tài nguyên"),
            BadRequestException => (HttpStatusCode.BadRequest, "Yêu cầu không hợp lệ"),
            UnauthorizedException => (HttpStatusCode.Unauthorized, "Chưa xác thực"),
            ForbiddenException => (HttpStatusCode.Forbidden, "Không có quyền truy cập"),
            ConflictException => (HttpStatusCode.Conflict, "Xung đột dữ liệu"),
            ValidationException validationEx => (HttpStatusCode.BadRequest, "Lỗi xác thực dữ liệu"),
            _ => (HttpStatusCode.InternalServerError, "Lỗi hệ thống")
        };

        // Log theo severity
        if (statusCode == HttpStatusCode.InternalServerError)
        {
            _logger.LogError(exception, "Lỗi hệ thống không xử lý được: {Message}", exception.Message);
        }
        else
        {
            _logger.LogWarning("Lỗi nghiệp vụ ({StatusCode}): {Message}", (int)statusCode, exception.Message);
        }

        var problemDetails = new ProblemDetails
        {
            Status = (int)statusCode,
            Title = title,
            Detail = exception.Message,
            Instance = context.Request.Path,
            Type = $"https://httpstatuses.com/{(int)statusCode}"
        };

        // Thêm traceId để debug
        problemDetails.Extensions["traceId"] = context.TraceIdentifier;

        // Thêm validation errors nếu là ValidationException
        if (exception is ValidationException validationException)
        {
            problemDetails.Extensions["errors"] = validationException.Errors;
        }

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = (int)statusCode;

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        };

        await context.Response.WriteAsJsonAsync(problemDetails, options);
    }
}

// ============================================================
// Custom Exceptions (đặt trong Domain/Exceptions/)
// ============================================================

namespace {{Namespace}}.Domain.Exceptions;

public class NotFoundException : Exception
{
    public NotFoundException(string entityName, object id)
        : base($"Không tìm thấy {entityName} với ID: {id}") { }
}

public class BadRequestException : Exception
{
    public BadRequestException(string message) : base(message) { }
}

public class UnauthorizedException : Exception
{
    public UnauthorizedException(string message = "Chưa xác thực")
        : base(message) { }
}

public class ForbiddenException : Exception
{
    public ForbiddenException(string message = "Không có quyền truy cập")
        : base(message) { }
}

public class ConflictException : Exception
{
    public ConflictException(string message) : base(message) { }
}

public class ValidationException : Exception
{
    public IDictionary<string, string[]> Errors { get; }

    public ValidationException(IDictionary<string, string[]> errors)
        : base("Có một hoặc nhiều lỗi xác thực xảy ra")
    {
        Errors = errors;
    }
}
