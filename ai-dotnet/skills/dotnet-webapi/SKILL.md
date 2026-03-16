---
name: dotnet-webapi
description: Phân tích và tạo mã nguồn ASP.NET Core Web API chuẩn theo convention dự án, bao gồm Controller, Service, Repository, Entity, DTO, Middleware, Exception Handling, Logging, Validator, Authentication và Dependency Injection.
license: MIT
metadata:
  author: dotnet-team
  version: "1.0"
---

# ASP.NET Core Web API - Analyze & Code Generation

## Khi nào sử dụng skill này
Sử dụng skill này khi bạn cần:
- Phân tích cấu trúc và convention của dự án ASP.NET Core Web API hiện tại
- Tạo mới các thành phần (Controller, Service, Repository, Entity, DTO, v.v.) theo chuẩn dự án
- Hiểu quy tắc đặt tên, namespace, attribute và pattern đang được áp dụng
- Triển khai Entity Framework Core với Code-First approach
- Xử lý exception, logging, validation theo chuẩn thống nhất
- Cấu hình Authentication/Authorization với JWT
- Tạo Middleware pipeline

## Available references (load on demand)

### Core Components
- **Entity Convention** (`references/entity.md`) - Tạo Entity kế thừa BaseEntity, dùng EF Core annotations, relationships
- **Service Layer** (`references/service-layer.md`) - Pattern cho service layer, dependency injection, async/await
- **Repository Pattern** (`references/repository-pattern.md`) - Generic repository, Unit of Work, query methods
- **Controller API** (`references/api.md`) - REST controller, action methods, routing, model binding
- **Request/Response DTOs** (`references/request.md`, `references/response.md`) - DTO pattern, validation attributes
- **Code Convention** (`references/code-convention.md`) - Naming, structure, formatting standards

### Infrastructure & Cross-cutting
- **Exception Handling** (`references/exception-handling.md`) - Global exception handler, custom exceptions, ProblemDetails
- **Logging** (`references/logging.md`) - Serilog config, structured logging, log levels
- **Validator** (`references/validator.md`) - FluentValidation, Data Annotations, custom validators
- **Middleware** (`references/middleware.md`) - Custom middleware, pipeline ordering, request/response interceptors
- **Dependency Injection** (`references/dependency-injection.md`) - Service registration, lifetime scopes, options pattern
- **Authentication** (`references/authentication.md`) - JWT Bearer, ASP.NET Core Identity, authorization policies

### Code Generation Templates
Templates sẵn có trong `assets/templates/`:
- `controller-template.cs` - API Controller với CRUD actions
- `service-template.cs` - Service với dependency injection
- `repository-template.cs` - Generic repository
- `entity-template.cs` - Entity với BaseEntity
- `dto-request-template.cs` - Request DTO với validation
- `dto-response-template.cs` - Response DTO
- `program-template.cs` - Program.cs (Minimal Hosting)
- `appsettings-template.json` - Application configuration
- `dbcontext-template.cs` - EF Core DbContext
- `middleware-template.cs` - Custom middleware
- `validator-template.cs` - FluentValidation validator

## Task → References mapping

### Tạo API CRUD mới
Đọc theo thứ tự:
1. `references/api.md` - Controller pattern
2. `references/entity.md` - Entity definition
3. `references/service-layer.md` - Service logic
4. `references/repository-pattern.md` - Data access
5. `references/request.md` - Request DTO
6. `references/response.md` - Response DTO
7. `references/validator.md` - Validation rules

### Thiết lập dự án mới
Đọc theo thứ tự:
1. `references/code-convention.md` - Project structure
2. `references/dependency-injection.md` - DI configuration
3. `references/logging.md` - Logging setup
4. `references/exception-handling.md` - Error handling
5. `references/middleware.md` - Middleware pipeline
6. `references/authentication.md` - Auth setup

### Thêm Entity mới
Đọc theo thứ tự:
1. `references/entity.md` - Entity convention
2. `references/repository-pattern.md` - Repository for entity
3. `references/service-layer.md` - Service for entity
