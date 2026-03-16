---
name: migration-database
description: Hướng dẫn triển khai và vận hành database migration theo chuẩn dự án (Entity Framework Core) bao gồm tạo migration, chạy migrate, rollback, seed data và troubleshooting.
license: MIT
metadata:
  author: dotnet-team
  version: "1.0"
---

# Migration Database (Entity Framework Core)

Skill này đóng gói cách dự án thực hiện **database migration** bằng **Entity Framework Core**.

## Khi nào sử dụng

- Tạo migration mới khi thay đổi Entity/DbContext
- Chạy migrate để cập nhật database schema
- Rollback về migration trước đó
- Tạo seed data cho môi trường development
- Troubleshoot các lỗi EF Core migration phổ biến

## Available references (load on demand)

- **EF Migrations** (`references/ef-migrations.md`) - Tạo, chạy, và quản lý migrations
- **Conventions** (`references/conventions.md`) - Quy tắc đặt tên và cấu trúc migration
- **Setup** (`references/setup.md`) - Cài đặt và cấu hình EF Core
- **Troubleshooting** (`references/troubleshooting.md`) - Xử lý lỗi thường gặp

## Quick start

### 1) Cài đặt EF Core tools

```bash
dotnet tool install --global dotnet-ef
```

### 2) Tạo migration mới

```bash
# Từ thư mục gốc Solution
dotnet ef migrations add TenMigration \
  -p src/Infrastructure \
  -s src/Api \
  -o Data/Migrations
```

### 3) Chạy migrate

```bash
dotnet ef database update -p src/Infrastructure -s src/Api
```

### 4) Rollback

```bash
# Rollback về migration cụ thể
dotnet ef database update TenMigrationTruoc -p src/Infrastructure -s src/Api

# Rollback toàn bộ
dotnet ef database update 0 -p src/Infrastructure -s src/Api
```

### 5) Xóa migration gần nhất (chưa apply)

```bash
dotnet ef migrations remove -p src/Infrastructure -s src/Api
```

## Task → References mapping

### Tạo migration mới
1. `references/conventions.md` - Đặt tên migration
2. `references/ef-migrations.md` - Quy trình tạo

### Cấu hình ban đầu
1. `references/setup.md` - Cài đặt packages & cấu hình
2. `references/conventions.md` - Cấu trúc thư mục

### Xử lý lỗi
1. `references/troubleshooting.md` - Các lỗi thường gặp
