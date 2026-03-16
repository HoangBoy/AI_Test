# Kế hoạch Triển khai: [TÊN TÍNH NĂNG]

**Nhánh**: `[###-tên-tính-năng]` | **Ngày**: [NGÀY] | **Đặc tả**: [liên kết]
**Đầu vào**: Đặc tả tính năng từ `/specs/[###-tên-tính-năng]/spec.md`

**Lưu ý**: Template này được điền bởi lệnh `/speckit.plan`. Xem `ai-dotnet/commands/speckit.plan.md` để biết quy trình.

## Tóm tắt

[Trích xuất từ đặc tả: yêu cầu chính + phương pháp kỹ thuật]

## Ngữ cảnh Kỹ thuật

**Ngôn ngữ/Phiên bản**: C# / .NET 8+
**Backend Framework**: ASP.NET Core Web API
**Frontend Framework**: React JS (TypeScript + Vite)
**ORM**: Entity Framework Core 8
**Database**: SQL Server / PostgreSQL / SQLite [hoặc CẦN LÀM RÕ]
**Authentication**: ASP.NET Core Identity + JWT Bearer
**Logging**: Serilog
**Validation**: FluentValidation
**Object Mapping**: AutoMapper / Mapster [hoặc CẦN LÀM RÕ]
**Kiểm thử**: xUnit + Moq + FluentAssertions
**Nền tảng Mục tiêu**: Windows / Linux / Docker [hoặc CẦN LÀM RÕ]
**Loại Dự án**: Full-Stack Web Application (Clean Architecture)
**Mục tiêu Hiệu năng**: [cụ thể, ví dụ: 1000 req/s, <200ms p95]
**Ràng buộc**: [cụ thể, ví dụ: <200ms p95, <100MB memory]

## Kiểm tra Hiến pháp

*CỔNG: Phải vượt qua trước khi nghiên cứu Giai đoạn 0. Kiểm tra lại sau thiết kế Giai đoạn 1.*

| Nguyên tắc | Trạng thái | Ghi chú |
|------------|-----------|---------|
| I. Nạp Skills | ✅ / ❌ | [chi tiết] |
| II. Resolve Skill qua Location | ✅ / ❌ | [chi tiết] |
| III. Ngôn ngữ Tiếng Việt | ✅ / ❌ | [chi tiết] |
| IV. Clean Architecture .NET | ✅ / ❌ | [chi tiết] |
| V. Spec-First Development | ✅ / ❌ | [chi tiết] |
| VI. Quy ước Đặt tên .NET | ✅ / ❌ | [chi tiết] |

## Cấu trúc Dự án

### Tài liệu (tính năng này)

```text
specs/[###-feature]/
├── spec.md              # Đặc tả tính năng
├── plan.md              # File này
├── research.md          # Nghiên cứu kỹ thuật
├── data-model.md        # Mô hình dữ liệu EF Core
├── quickstart.md        # Hướng dẫn chạy nhanh
├── contracts/           # API contracts
└── tasks.md             # Danh sách tác vụ
```

### Mã nguồn (.NET Clean Architecture)

```text
Solution.sln
├── src/
│   ├── MyApp.Api/                  # ASP.NET Core Web API
│   │   ├── Controllers/
│   │   ├── Middleware/
│   │   ├── Filters/
│   │   ├── Extensions/
│   │   ├── Program.cs
│   │   └── appsettings.json
│   ├── MyApp.Application/          # Business Logic
│   │   ├── DTOs/
│   │   │   ├── Requests/
│   │   │   └── Responses/
│   │   ├── Interfaces/
│   │   ├── Services/
│   │   ├── Validators/
│   │   └── Mappings/
│   ├── MyApp.Domain/               # Domain Layer
│   │   ├── Entities/
│   │   ├── Enums/
│   │   ├── Exceptions/
│   │   ├── Interfaces/
│   │   └── Common/
│   ├── MyApp.Infrastructure/       # Data Access
│   │   ├── Data/
│   │   │   ├── AppDbContext.cs
│   │   │   └── Configurations/
│   │   ├── Repositories/
│   │   ├── Migrations/
│   │   └── Services/
├── client/                          # React Frontend
│   ├── src/
│   │   ├── components/
│   │   ├── pages/
│   │   ├── hooks/
│   │   ├── services/
│   │   ├── store/
│   │   ├── types/
│   │   ├── utils/
│   │   ├── App.tsx
│   │   └── main.tsx
│   ├── public/
│   ├── package.json
│   ├── tsconfig.json
│   └── vite.config.ts
├── tests/
│   ├── MyApp.Api.Tests/
│   ├── MyApp.Application.Tests/
│   ├── MyApp.Domain.Tests/
│   └── MyApp.Infrastructure.Tests/
└── docs/
```

**Quyết định Cấu trúc**: Clean Architecture với 4 .NET projects + React client + 4 test projects.

## Theo dõi Độ phức tạp

> **Chỉ điền NẾU Kiểm tra Hiến pháp có vi phạm cần giải thích**
