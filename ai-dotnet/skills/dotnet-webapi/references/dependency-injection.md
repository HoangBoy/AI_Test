# Dependency Injection Convention

## Đăng ký Service trong Program.cs

```csharp
// Program.cs - Sử dụng Extension Methods để tổ chức gọn
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddApiServices();
```

## Extension Methods cho DI Registration

```csharp
// src/Application/Extensions/ServiceCollectionExtensions.cs
namespace MyApp.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
    {
        // AutoMapper
        services.AddAutoMapper(Assembly.GetExecutingAssembly());

        // FluentValidation
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        // Application Services
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IOrderService, OrderService>();

        return services;
    }
}

// src/Infrastructure/Extensions/ServiceCollectionExtensions.cs
namespace MyApp.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // DbContext
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection")));

        // Repositories
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
```

## Service Lifetimes

| Lifetime | Khi nào dùng | Ví dụ |
|----------|-------------|-------|
| **Transient** | Stateless, lightweight | Validators, AutoMapper profiles |
| **Scoped** | Per-request state | Services, Repositories, DbContext, UnitOfWork |
| **Singleton** | Shared state, expensive to create | Configuration, Cache, HttpClientFactory |

## Options Pattern

```csharp
// Định nghĩa Options class
public class JwtSettings
{
    public const string SectionName = "Jwt";
    public string Secret { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int ExpirationInMinutes { get; set; } = 60;
}

// Đăng ký
builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection(JwtSettings.SectionName));

// Sử dụng
public class AuthService
{
    private readonly JwtSettings _jwtSettings;
    public AuthService(IOptions<JwtSettings> jwtSettings)
    {
        _jwtSettings = jwtSettings.Value;
    }
}
```

## Quy tắc DI

1. **LUÔN dùng constructor injection** (không dùng service locator)
2. **LUÔN dùng Interface** cho service registration
3. **Dùng Extension Methods** để tổ chức DI registration theo layer
4. **Dùng Options Pattern** cho configuration
5. **DbContext và Repositories**: Scoped lifetime
6. **Services**: Scoped lifetime
7. **KHÔNG inject Scoped vào Singleton**
