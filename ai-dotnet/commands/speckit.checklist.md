---
description: Tạo checklist tùy chỉnh cho tính năng hiện tại dựa trên yêu cầu người dùng.
---

## Mục đích Checklist: "Unit Tests cho Tiếng Anh"

**KHÁI NIỆM QUAN TRỌNG**: Checklist là **UNIT TESTS CHO VIỆC VIẾT YÊU CẦU** - chúng xác thực chất lượng, sự rõ ràng, và tính đầy đủ của các yêu cầu trong một lĩnh vực cụ thể.

**KHÔNG dùng để xác minh/kiểm thử**:
- ❌ KHÔNG "Verify Controller trả về 200 OK"
- ❌ KHÔNG "Test React component render đúng"
- ❌ KHÔNG "Confirm EF Core migration chạy thành công"

**DÙNG để xác thực chất lượng yêu cầu**:
- ✅ "Các yêu cầu API endpoint có định nghĩa đầy đủ HTTP method, route, request/response DTO không?"
- ✅ "Các yêu cầu React component có mô tả rõ state management và props/hooks không?"
- ✅ "Spec có định nghĩa xử lý khi API trả về lỗi trên React UI không?"

## Đầu vào của người dùng

```text
$ARGUMENTS
```

Bạn **BẮT BUỘC** phải xem xét đầu vào của người dùng trước khi tiếp tục (nếu không rỗng).

## Các bước thực thi

1. **Setup**: Chạy script kiểm tra điều kiện tiên quyết:
   - **PowerShell**: `ai-dotnet/scripts/powershell/check-prerequisites.ps1 -Json`
   - **Bash**: `ai-dotnet/scripts/bash/check-prerequisites.sh --json`

2. **Clarify intent**: Tạo tối đa BA câu hỏi từ ngữ cảnh người dùng + tín hiệu từ spec/plan/tasks.

3. **Understand user request**: Kết hợp `$ARGUMENTS` + câu trả lời:
   - Xác định theme checklist (ví dụ: api, react-ui, security, ef-core, deploy)
   - Tổng hợp must-have items

4. **Load feature context**: Đọc spec.md, plan.md, tasks.md từ FEATURE_DIR.

5. **Generate checklist**:
   - Tạo `FEATURE_DIR/checklists/` nếu chưa có
   - Tên file: `[domain].md` (ví dụ: `api.md`, `react-ui.md`, `security.md`, `ef-core.md`)
   - Đánh số CHK001, CHK002, ...

   **Các domain checklist phổ biến cho .NET Full-Stack**:

   ### API Checklist
   - Endpoint naming conventions (RESTful)
   - HTTP method usage (GET, POST, PUT, DELETE, PATCH)
   - Request validation (FluentValidation / Data Annotations)
   - Response format consistency
   - Error response standardization (ProblemDetails)
   - Authentication/Authorization requirements
   - Rate limiting specifications
   - API versioning strategy

   ### React UI Checklist
   - Component hierarchy and composition
   - State management approach (Zustand, Redux Toolkit, React Query, etc.)
   - Loading/Error/Empty states
   - Form validation (React Hook Form + Zod/Yup)
   - Responsive design requirements (CSS Modules, Tailwind CSS, styled-components)
   - Accessibility (ARIA, keyboard navigation)
   - Client-side routing (React Router)
   - API error handling và retry logic

   ### Entity Framework Core Checklist
   - Entity relationships completeness
   - Index definitions
   - Cascade delete behavior
   - Seed data requirements
   - Concurrency handling
   - Soft delete vs hard delete

   ### Security Checklist
   - Authentication flow (JWT, Cookie, OAuth2)
   - Authorization policies/roles
   - CORS configuration
   - Data encryption at rest/in transit
   - Input sanitization
   - CSRF protection

   ### Deployment Checklist
   - Docker configuration
   - Environment variables
   - Health check endpoints
   - Logging configuration (Serilog, etc.)
   - Connection string management
   - CI/CD pipeline requirements
