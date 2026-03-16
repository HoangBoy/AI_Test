# Code Convention - .NET Backend

## Cấu trúc Solution (Clean Architecture)

```
Solution.sln
├── src/
│   ├── MyApp.Api/              # Presentation Layer
│   │   ├── Controllers/        # API Controllers
│   │   ├── Middleware/          # Custom Middleware
│   │   ├── Filters/            # Action/Exception Filters
│   │   ├── Extensions/         # Service registration extensions
│   │   └── Program.cs          # Entry point
│   ├── MyApp.Application/      # Application Layer
│   │   ├── DTOs/               # Data Transfer Objects
│   │   │   ├── Requests/       # Input DTOs
│   │   │   └── Responses/      # Output DTOs
│   │   ├── Interfaces/         # Service contracts
│   │   ├── Services/           # Business logic implementations
│   │   ├── Validators/         # FluentValidation validators
│   │   └── Mappings/           # AutoMapper profiles
│   ├── MyApp.Domain/           # Domain Layer
│   │   ├── Entities/           # Domain entities
│   │   ├── Enums/              # Enumeration types
│   │   ├── Exceptions/         # Domain exceptions
│   │   ├── Interfaces/         # Repository contracts
│   │   └── Common/             # Base classes, Value Objects
│   └── MyApp.Infrastructure/   # Infrastructure Layer
│       ├── Data/               # DbContext, Configurations
│       │   └── Configurations/ # Entity configurations (Fluent API)
│       ├── Repositories/       # Repository implementations
│       ├── Migrations/         # EF Core migrations
│       └── Services/           # External service implementations
└── tests/
    ├── MyApp.Api.Tests/
    ├── MyApp.Application.Tests/
    ├── MyApp.Domain.Tests/
    └── MyApp.Infrastructure.Tests/
```

## Quy tắc Namespace

```csharp
// Theo cấu trúc thư mục
namespace MyApp.Api.Controllers;
namespace MyApp.Application.DTOs.Requests;
namespace MyApp.Application.Services;
namespace MyApp.Domain.Entities;
namespace MyApp.Infrastructure.Data;
namespace MyApp.Infrastructure.Repositories;
```

## Quy tắc Đặt tên

| Thành phần | Convention | Ví dụ |
|-----------|-----------|-------|
| Solution | PascalCase | `MyApp.sln` |
| Project | PascalCase.Layer | `MyApp.Api`, `MyApp.Domain` |
| Namespace | PascalCase | `MyApp.Application.Services` |
| Class | PascalCase | `UserService`, `ProductRepository` |
| Interface | I + PascalCase | `IUserService`, `IProductRepository` |
| Method | PascalCase | `GetByIdAsync`, `CreateUserAsync` |
| Property | PascalCase | `FirstName`, `CreatedAt` |
| Private field | _ + camelCase | `_userRepository`, `_logger` |
| Parameter | camelCase | `userId`, `createRequest` |
| Local variable | camelCase | `existingUser`, `filteredList` |
| Constant | PascalCase | `MaxRetryCount`, `DefaultPageSize` |
| Enum | PascalCase | `UserStatus`, `OrderType` |
| Enum value | PascalCase | `Active`, `Pending`, `Completed` |

## Hậu tố theo loại (Suffixes)

| Loại | Hậu tố | Ví dụ |
|-----|--------|-------|
| Controller | Controller | `UsersController` |
| Service | Service | `UserService` |
| Repository | Repository | `UserRepository` |
| Validator | Validator | `CreateUserRequestValidator` |
| Request DTO | Request | `CreateUserRequest` |
| Response DTO | Response | `UserResponse` |
| Exception | Exception | `NotFoundException` |
| Middleware | Middleware | `ExceptionHandlingMiddleware` |
| Filter | Filter | `ValidationFilter` |
| Configuration | Configuration | `UserConfiguration` |
| Extension | Extensions | `ServiceCollectionExtensions` |

## Quy tắc Tham chiếu giữa Layers

```
Api → Application → Domain ← Infrastructure
         ↑                        |
         +------------------------+
```

- **Domain**: KHÔNG phụ thuộc vào bất kỳ layer nào
- **Application**: Phụ thuộc vào Domain
- **Infrastructure**: Phụ thuộc vào Domain (triển khai interfaces)
- **Api**: Phụ thuộc vào Application và Infrastructure (DI registration)

## Quy tắc Async

- Tất cả I/O operations PHẢI dùng async/await
- Method async PHẢI có hậu tố `Async` (ví dụ: `GetByIdAsync`)
- KHÔNG dùng `.Result` hoặc `.Wait()` (blocking calls)
- CancellationToken PHẢI được truyền qua các method layers
