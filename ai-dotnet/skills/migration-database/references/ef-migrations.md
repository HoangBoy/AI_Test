# EF Core Migrations

## Tạo Migration

```bash
# Cú pháp:
dotnet ef migrations add <TenMigration> \
  -p <ProjectChứaDbContext> \
  -s <ProjectStartup> \
  -o <ThưMụcOutput>

# Ví dụ:
dotnet ef migrations add AddUserTable \
  -p src/Infrastructure \
  -s src/Api \
  -o Data/Migrations
```

## Chạy Migration

```bash
# Apply tất cả pending migrations
dotnet ef database update -p src/Infrastructure -s src/Api

# Apply đến migration cụ thể
dotnet ef database update AddUserTable -p src/Infrastructure -s src/Api
```

## Rollback

```bash
# Rollback về migration trước
dotnet ef database update PreviousMigration -p src/Infrastructure -s src/Api

# Rollback toàn bộ
dotnet ef database update 0 -p src/Infrastructure -s src/Api
```

## Generate SQL Script

```bash
# Script từ migration A đến B
dotnet ef migrations script MigrationA MigrationB \
  -p src/Infrastructure -s src/Api \
  -o migrations.sql

# Script idempotent (an toàn chạy nhiều lần)
dotnet ef migrations script --idempotent \
  -p src/Infrastructure -s src/Api \
  -o migrations.sql
```

## Seed Data

```csharp
// Trong EntityConfiguration
builder.HasData(
    new User
    {
        Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
        FirstName = "Admin",
        LastName = "System",
        Email = "admin@system.com",
        Status = UserStatus.Active,
        CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
    }
);

// Hoặc trong DbContext.OnModelCreating
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
}
```

## Migration Programmatically (cho CI/CD)

```csharp
// Program.cs
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
}
```
