# Logging Convention - Serilog

## Cài đặt NuGet Packages

```xml
<PackageReference Include="Serilog.AspNetCore" Version="8.*" />
<PackageReference Include="Serilog.Sinks.Console" Version="5.*" />
<PackageReference Include="Serilog.Sinks.File" Version="5.*" />
<PackageReference Include="Serilog.Enrichers.Environment" Version="2.*" />
<PackageReference Include="Serilog.Enrichers.Thread" Version="3.*" />
```

## Cấu hình trong Program.cs

```csharp
builder.Host.UseSerilog((context, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration));
```

## Cấu hình trong appsettings.json

```json
{
  "Serilog": {
    "Using": ["Serilog.Sinks.Console", "Serilog.Sinks.File"],
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft": "Warning",
        "Microsoft.EntityFrameworkCore": "Warning",
        "System": "Warning"
      }
    },
    "WriteTo": [
      {
        "Name": "Console",
        "Args": {
          "outputTemplate": "[{Timestamp:HH:mm:ss} {Level:u3}] {SourceContext}: {Message:lj}{NewLine}{Exception}"
        }
      },
      {
        "Name": "File",
        "Args": {
          "path": "logs/app-.log",
          "rollingInterval": "Day",
          "retainedFileCountLimit": 30,
          "outputTemplate": "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {SourceContext}: {Message:lj}{NewLine}{Exception}"
        }
      }
    ],
    "Enrich": ["FromLogContext", "WithMachineName", "WithThreadId"]
  }
}
```

## Quy tắc Logging

### Log Levels

| Level | Khi nào dùng | Ví dụ |
|-------|-------------|-------|
| `Verbose` | Debug chi tiết | Method entry/exit, variable values |
| `Debug` | Thông tin phát triển | Query details, configuration loaded |
| `Information` | Sự kiện nghiệp vụ | User đăng nhập, Order tạo mới |
| `Warning` | Bất thường nhưng xử lý được | Retry, fallback, deprecated API |
| `Error` | Lỗi cần khắc phục | Exception, database connection failed |
| `Fatal` | Ứng dụng không thể tiếp tục | Configuration missing, startup failed |

### Structured Logging

```csharp
// ✅ ĐÚNG: Structured logging
_logger.LogInformation("Người dùng {UserId} đã đăng nhập từ {IpAddress}", userId, ipAddress);
_logger.LogError(exception, "Lỗi khi tạo đơn hàng {OrderId} cho người dùng {UserId}", orderId, userId);

// ❌ SAI: String interpolation
_logger.LogInformation($"Người dùng {userId} đã đăng nhập từ {ipAddress}");
```

### Quy tắc

1. **LUÔN dùng structured logging** (template, KHÔNG string interpolation)
2. **LUÔN inject `ILogger<T>`** với generic parameter là class hiện tại
3. **KHÔNG log sensitive data** (password, token, credit card)
4. **Log ở đầu** mỗi method quan trọng (Information) và **khi exception** (Error)
5. **Dùng log scopes** cho request correlation
