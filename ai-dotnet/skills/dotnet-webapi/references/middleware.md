# Middleware Convention

## Custom Middleware Template

```csharp
namespace MyApp.Api.Middleware;

public class RequestTimingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestTimingMiddleware> _logger;

    public RequestTimingMiddleware(
        RequestDelegate next,
        ILogger<RequestTimingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();

        // Thực hiện trước request
        context.Response.OnStarting(() =>
        {
            stopwatch.Stop();
            context.Response.Headers["X-Response-Time"] =
                $"{stopwatch.ElapsedMilliseconds}ms";
            return Task.CompletedTask;
        });

        await _next(context);

        // Log sau request
        _logger.LogInformation(
            "Request {Method} {Path} hoàn thành trong {ElapsedMs}ms với status {StatusCode}",
            context.Request.Method,
            context.Request.Path,
            stopwatch.ElapsedMilliseconds,
            context.Response.StatusCode);
    }
}
```

## Đăng ký Middleware Pipeline (Program.cs)

```csharp
// Thứ tự middleware quan trọng!
app.UseMiddleware<ExceptionHandlingMiddleware>();   // 1. Exception handling (đầu tiên)
app.UseMiddleware<RequestTimingMiddleware>();        // 2. Timing
app.UseSerilogRequestLogging();                     // 3. Request logging
app.UseHttpsRedirection();                          // 4. HTTPS redirect
app.UseCors("AllowFrontend");                       // 5. CORS
app.UseAuthentication();                            // 6. Authentication
app.UseAuthorization();                             // 7. Authorization
app.MapControllers();                               // 8. Endpoints
```

## Quy tắc Middleware

1. **Exception Handling** PHẢI là middleware đầu tiên trong pipeline
2. **Authentication** trước **Authorization**
3. **CORS** phải trước **Authentication**
4. **KHÔNG inject Scoped services** trong middleware constructor (dùng `HttpContext.RequestServices`)
5. **LUÔN gọi `await _next(context)`** (trừ khi cố ý short-circuit)
