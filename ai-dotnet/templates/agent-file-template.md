# Hướng dẫn Phát triển [TÊN DỰ ÁN]

Được tạo tự động từ tất cả các file kế hoạch tính năng. Cập nhật lần cuối: [NGÀY]

## Công nghệ Đang sử dụng

**Backend**: ASP.NET Core Web API (.NET 8+)
**Frontend**: React JS (TypeScript + Vite)
**Database**: Entity Framework Core + SQL Server / PostgreSQL
**Authentication**: JWT Bearer + ASP.NET Core Identity

## Cấu trúc Dự án

```text
[CẤU TRÚC THỰC TẾ TỪ CÁC KẾ HOẠCH]
```

## Các Lệnh

```bash
# Build toàn bộ Solution
dotnet build

# Chạy Backend API
dotnet run --project src/Api

# Chạy Frontend React
cd client
npm install
npm run dev

# Chạy Tests
dotnet test

# Tạo Migration
dotnet ef migrations add <TenMigration> -p src/Infrastructure -s src/Api

# Apply Migration
dotnet ef database update -p src/Infrastructure -s src/Api

# Restore NuGet packages
dotnet restore
```

## Phong cách Code

- **Naming**: Microsoft .NET Naming Guidelines
- **Architecture**: Clean Architecture (Domain → Application → Infrastructure → Api/Web)
- **Pattern**: Repository + UnitOfWork + Service + Controller
- **Validation**: FluentValidation
- **Logging**: Serilog (Structured Logging)
- **Error Handling**: Global Exception Middleware + ProblemDetails (RFC 7807)

## Thay đổi Gần đây

[3 TÍNH NĂNG CUỐI CÙNG VÀ NHỮNG GÌ CHÚNG ĐÃ THÊM]

<!-- NỘI DUNG BỔ SUNG THỦ CÔNG BẮT ĐẦU -->
<!-- NỘI DUNG BỔ SUNG THỦ CÔNG KẾT THÚC -->
