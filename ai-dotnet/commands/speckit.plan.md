---
description: Thực thi quy trình lập kế hoạch triển khai sử dụng template kế hoạch để tạo các artifact thiết kế.
handoffs:
  - label: Tạo Tasks
    agent: speckit.tasks
    prompt: Phân rã kế hoạch thành các tác vụ
    send: true
  - label: Tạo Checklist
    agent: speckit.checklist
    prompt: Tạo checklist cho lĩnh vực sau...
---

## Đầu vào của người dùng

```text
$ARGUMENTS
```

Bạn **BẮT BUỘC** phải xem xét đầu vào của người dùng trước khi tiếp tục (nếu không rỗng).

## Dàn ý

1. **Thiết lập**: Chạy script thiết lập plan từ thư mục gốc repo:
   - **PowerShell**: `ai-dotnet/scripts/powershell/setup-plan.ps1 -Json`
   - **Bash**: `ai-dotnet/scripts/bash/setup-plan.sh --json`
   
   Phân tích JSON để lấy FEATURE_SPEC, IMPL_PLAN, SPECS_DIR, BRANCH.

2. **Tải ngữ cảnh**: Đọc FEATURE_SPEC và `ai-dotnet/memory/constitution.md`. Tải template IMPL_PLAN (đã được sao chép).

3. **Thực thi quy trình kế hoạch**: Theo cấu trúc trong template IMPL_PLAN để:
   - Điền Ngữ cảnh Kỹ thuật:
     - **Ngôn ngữ**: C# / .NET 8+
     - **Backend Framework**: ASP.NET Core Web API
     - **Frontend Framework**: React JS (TypeScript + Vite)
     - **ORM**: Entity Framework Core
     - **Database**: SQL Server / PostgreSQL / SQLite
     - **Authentication**: ASP.NET Core Identity + JWT
   - Đánh dấu các điểm chưa biết là "NEEDS CLARIFICATION"
   - Điền phần Kiểm tra Hiến pháp từ hiến pháp
   - Đánh giá các cổng (ERROR nếu các vi phạm không được biện minh)
   - Giai đoạn 0: Tạo research.md (giải quyết tất cả NEEDS CLARIFICATION)
   - Giai đoạn 1: Tạo data-model.md, contracts/, quickstart.md
   - Giai đoạn 1: Cập nhật ngữ cảnh agent bằng cách chạy script agent
   - Đánh giá lại Kiểm tra Hiến pháp sau thiết kế

4. **Dừng và báo cáo**: Lệnh kết thúc sau khi lập kế hoạch Giai đoạn 2. Báo cáo branch, đường dẫn IMPL_PLAN, và các artifact đã tạo.

## Các giai đoạn

### Giai đoạn 0: Dàn ý & Nghiên cứu

1. **Trích xuất các điểm chưa biết từ Ngữ cảnh Kỹ thuật**:
   - Với mỗi NEEDS CLARIFICATION → tác vụ nghiên cứu
   - Với mỗi phụ thuộc NuGet → tác vụ kiểm tra tương thích
   - Với mỗi tích hợp → tác vụ mẫu

2. **Tạo và điều phối các agent nghiên cứu**:
   - Nghiên cứu best practices cho ASP.NET Core Web API
   - Nghiên cứu React component patterns và hooks
   - Nghiên cứu EF Core migration strategy
   - Nghiên cứu authentication/authorization flow

3. **Tạo research.md**: Tổng hợp kết quả nghiên cứu vào SPECS_DIR/research.md

### Giai đoạn 1: Thiết kế Chi tiết

1. **Tạo data-model.md**:
   - Entities với EF Core annotations
   - Relationships (1-1, 1-N, N-N)
   - Value Objects
   - Enum types

2. **Tạo contracts/**:
   - API endpoint definitions
   - Request/Response DTOs
   - Error response format
   - SignalR hub contracts (nếu cần)

3. **Tạo quickstart.md**:
   - Hướng dẫn chạy Backend (dotnet run)
   - Hướng dẫn chạy Frontend (npm run dev / yarn dev)
   - Kịch bản test cơ bản

4. **Cập nhật agent context**:
   - **PowerShell**: `ai-dotnet/scripts/powershell/update-agent-context.ps1`
   - **Bash**: `ai-dotnet/scripts/bash/update-agent-context.sh`

### Giai đoạn 2: Cấu trúc Dự án .NET

Xác định cấu trúc Solution:

```text
Solution.sln
├── src/
│   ├── Api/                    # ASP.NET Core Web API
│   │   ├── Controllers/
│   │   ├── Middleware/
│   │   ├── Filters/
│   │   └── Program.cs
│   ├── Application/            # Business Logic (Services)
│   │   ├── DTOs/
│   │   ├── Interfaces/
│   │   ├── Services/
│   │   ├── Validators/
│   │   └── Mappings/
│   ├── Domain/                 # Domain Entities
│   │   ├── Entities/
│   │   ├── Enums/
│   │   ├── Exceptions/
│   │   └── Interfaces/
│   ├── Infrastructure/         # Data Access & External Services
│   │   ├── Data/
│   │   ├── Repositories/
│   │   ├── Migrations/
│   │   └── Services/
│├── client/                     # React Frontend
│   ├── src/
│   │   ├── components/
│   │   ├── pages/
│   │   ├── hooks/
│   │   ├── services/
│   │   ├── store/
│   │   ├── types/
│   │   └── utils/
│   ├── public/
│   ├── package.json
│   ├── tsconfig.json
│   └── vite.config.ts
├── tests/
│   ├── Api.Tests/
│   ├── Application.Tests/
│   ├── Domain.Tests/
│   └── Infrastructure.Tests/
└── docs/
```
