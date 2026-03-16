# Entity Convention - EF Core

## Base Entity

```csharp
namespace MyApp.Domain.Common;

public abstract class BaseEntity
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
}
```

## Entity Example

```csharp
namespace MyApp.Domain.Entities;

public class User : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public UserStatus Status { get; set; } = UserStatus.Active;

    // Navigation properties
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public UserProfile? Profile { get; set; }
}
```

## Enum Convention

```csharp
namespace MyApp.Domain.Enums;

public enum UserStatus
{
    Active = 1,
    Inactive = 2,
    Suspended = 3,
    Deleted = 4
}
```

## Entity Configuration (Fluent API)

```csharp
namespace MyApp.Infrastructure.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        builder.HasKey(u => u.Id);

        builder.Property(u => u.FirstName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(u => u.LastName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(256);

        builder.HasIndex(u => u.Email)
            .IsUnique();

        builder.Property(u => u.Status)
            .HasConversion<int>();

        // Soft delete query filter
        builder.HasQueryFilter(u => !u.IsDeleted);

        // Relationships
        builder.HasMany(u => u.Orders)
            .WithOne(o => o.User)
            .HasForeignKey(o => o.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(u => u.Profile)
            .WithOne(p => p.User)
            .HasForeignKey<UserProfile>(p => p.UserId);
    }
}
```

## Quy tắc Entity

1. **LUÔN kế thừa `BaseEntity`** để có audit fields
2. **LUÔN dùng Fluent API** cho configuration (không dùng Data Annotations trên Entity)
3. **LUÔN đặt `HasQueryFilter`** cho soft delete
4. **KHÔNG đặt logic** trong Entity (Entity là POCO)
5. **Dùng navigation properties** cho relationships
6. **Khởi tạo collections** trong declaration (`new List<T>()`)
7. **Dùng `Guid`** cho Primary Key
8. **Enum PHẢI có giá trị số** bắt đầu từ 1
