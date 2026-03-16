# Migration Conventions

## Đặt tên Migration

Format: `YYYYMMDDHHmm_MoTaNgan`

Ví dụ:
- `202602250900_InitialCreate`
- `202602251000_AddUserTable`
- `202602251030_AddOrderUserRelationship`
- `202602251100_AddEmailIndexToUser`
- `202602251130_AlterUserAddPhoneColumn`

## Thứ tự đặt tên prefix

| Prefix | Ý nghĩa |
|--------|---------|
| `Add` | Thêm bảng, cột, index mới |
| `Alter` | Thay đổi cột, constraint hiện có |
| `Remove` | Xóa bảng, cột, index |
| `Rename` | Đổi tên |
| `Seed` | Thêm dữ liệu mẫu |
| `Fix` | Sửa lỗi migration trước |

## Cấu trúc thư mục

```
src/Infrastructure/
├── Data/
│   ├── AppDbContext.cs
│   ├── Configurations/
│   │   ├── UserConfiguration.cs
│   │   ├── OrderConfiguration.cs
│   │   └── ProductConfiguration.cs
│   └── Migrations/
│       ├── 20260225090000_InitialCreate.cs
│       ├── 20260225090000_InitialCreate.Designer.cs
│       ├── 20260225100000_AddUserTable.cs
│       └── AppDbContextModelSnapshot.cs
```

## Quy tắc

1. **MỖI migration** chỉ nên chứa MỘT thay đổi logic
2. **KHÔNG sửa** migration đã apply vào database
3. **LUÔN review** migration generated code trước khi apply
4. **Seed data** đặt trong EntityConfiguration, KHÔNG trong migration
5. **Backup database** trước khi chạy migration trên production
