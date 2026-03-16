# Troubleshooting EF Core Migrations

## Lỗi thường gặp

### 1. "No DbContext was found in assembly"

**Nguyên nhân**: EF tools không tìm thấy DbContext
**Giải pháp**:
```bash
# Chỉ định đúng project và startup project
dotnet ef migrations add Init -p src/Infrastructure -s src/Api
```

### 2. "Unable to create an object of type 'AppDbContext'"

**Nguyên nhân**: Thiếu Design-time DbContext factory
**Giải pháp**: Thêm `IDesignTimeDbContextFactory`:
```csharp
public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();

        var builder = new DbContextOptionsBuilder<AppDbContext>();
        builder.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));

        return new AppDbContext(builder.Options);
    }
}
```

### 3. "The migration has already been applied"

**Nguyên nhân**: Cố gắng apply migration đã tồn tại
**Giải pháp**:
```bash
dotnet ef migrations list -p src/Infrastructure -s src/Api
dotnet ef database update <LastAppliedMigration> -p src/Infrastructure -s src/Api
```

### 4. "Pending model changes"

**Nguyên nhân**: Có thay đổi Entity chưa tạo migration
**Giải pháp**:
```bash
dotnet ef migrations add <TenMoTa> -p src/Infrastructure -s src/Api
```

### 5. Connection timeout

**Nguyên nhân**: Database server không phản hồi
**Giải pháp**: Kiểm tra connection string, firewall, và database service status

### 6. "Column already exists" khi migrate

**Nguyên nhân**: Migration không đồng bộ với database thực tế
**Giải pháp**:
```bash
# Xóa migration và tạo lại từ trạng thái hiện tại
dotnet ef migrations remove -p src/Infrastructure -s src/Api
dotnet ef migrations add <TenMoi> -p src/Infrastructure -s src/Api
```
