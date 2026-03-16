# AI-Driven Spec-First Development Framework (.NET Full-Stack)

Bộ công cụ phát triển phần mềm theo phương pháp **Spec-First Development** cho **.NET Full-Stack** (ASP.NET Core Web API + React JS).

## Tổng quan

Framework này tự động hóa quy trình phát triển phần mềm từ đặc tả đến triển khai, được thiết kế cho AI agent và đội phát triển .NET + React.

### Kiến trúc hỗ trợ

- **Backend**: ASP.NET Core Web API (.NET 8+)
- **Frontend**: React JS (TypeScript, Vite)
- **Database**: Entity Framework Core (SQL Server, PostgreSQL, SQLite)
- **Authentication**: ASP.NET Core Identity + JWT

## Cài đặt

### Yêu cầu hệ thống

- [.NET SDK 8.0+](https://dotnet.microsoft.com/download)
- [Git](https://git-scm.com/)
- PowerShell 5.1+ hoặc Bash (WSL/Linux/macOS)

### Cài đặt nhanh

```powershell
# Clone và thiết lập
git clone <your-repo-url>
cd <your-repo>

# Kiểm tra .NET SDK
dotnet --version

# Restore dependencies (nếu đã có solution)
dotnet restore
```

## Quy trình Spec-First Development

```
/speckit.specify  → Tạo đặc tả tính năng (spec.md)
/speckit.clarify  → Làm rõ các điểm mơ hồ trong spec
/speckit.plan     → Lập kế hoạch triển khai (plan.md)
/speckit.tasks    → Phân rã thành các task cụ thể (tasks.md)
/speckit.checklist→ Tạo checklist kiểm tra chất lượng
/speckit.analyze  → Phân tích tính nhất quán giữa artifacts
/speckit.implement→ Thực thi triển khai code
```

## Cấu trúc dự án

```
ai-dotnet/
├── commands/              # Các lệnh speckit (workflow commands)
├── memory/                # Hiến pháp dự án (constitution)
├── skills/                # Kỹ năng chuyên môn cho AI
│   ├── dotnet-webapi/     # Skill ASP.NET Core Web API
│   ├── react-frontend/    # Skill React JS Frontend
│   ├── migration-database/# Skill EF Core Migrations
│   └── agent-skills-creation/ # Skill tạo skills mới
├── templates/             # Templates cho spec, plan, tasks, checklist
└── scripts/               # Script tự động hóa (PowerShell + Bash)
    ├── powershell/        # Scripts cho Windows
    └── bash/              # Scripts cho Linux/macOS
```

## Skills

| Skill | Mô tả |
|-------|--------|
| `dotnet-webapi` | Phát triển ASP.NET Core Web API: Controller, Service, Repository, Entity, DTO, Middleware, Validation |
| `react-frontend` | Phát triển React JS Frontend: Components, Pages, Routing, State Management (Zustand/Redux), Forms, API Client (Axios/Fetch) |
| `migration-database` | Quản lý database migration với Entity Framework Core |
| `agent-skills-creation` | Hướng dẫn tạo Agent Skills mới theo chuẩn agentskills.io |

## Tham khảo

- [ASP.NET Core Documentation](https://learn.microsoft.com/aspnet/core)
- [React Documentation](https://react.dev)
- [Vite Documentation](https://vitejs.dev)
- [Entity Framework Core](https://learn.microsoft.com/ef/core)
- [Agent Skills Specification](https://agentskills.io/specification)
