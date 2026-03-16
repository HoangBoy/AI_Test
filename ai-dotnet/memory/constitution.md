<!--
  Sync Impact Report
  - Version: 1.0.0
  - Principles Modified: N/A (khởi tạo lần đầu)
  - New Sections: All
  - Sections Removed: None
  - Templates Updated:
    - ✅ ai-dotnet/memory/constitution.md
    - ✅ ai-dotnet/templates/spec-template.md
    - ✅ ai-dotnet/templates/plan-template.md
    - ✅ ai-dotnet/templates/tasks-template.md
    - ✅ ai-dotnet/templates/checklist-template.md
  - TODO: None
-->

# Hiến pháp Dự án .NET Full-Stack

## Nguyên tắc Cốt lõi

### I. Nạp Skills (Mandatory Loading)
Mọi phiên làm việc hoặc đặc tả (specification) phụ thuộc vào skills BẮT BUỘC phải nạp dữ liệu skills trước khi thực hiện bất kỳ thao tác nào khác.

- **Nguồn dữ liệu**: File `@ai-dotnet/.generated/skills-context.xml`.
- **Quy tắc tối thiểu**:
  - Agent PHẢI đọc file XML này vào context (hoặc bộ nhớ làm việc) trước khi resolve bất kỳ skill nào.
  - Agent PHẢI xác định danh sách skill cần nạp (skill names) từ một trong các nguồn sau (ưu tiên theo thứ tự):
    1) `skills:` trong *frontmatter* của command/agent đang được dùng.
    2) `skills:` trong spec/plan template nếu có.
    3) Nếu không có khai báo `skills:`, chỉ khi thực sự cần mới được nạp theo yêu cầu tác vụ.
- **Quy tắc bắt buộc (anti-missing)**: Nếu đã xác định được `skills:` khác rỗng, Agent PHẢI coi đây là bước "gating" và không được tiếp tục các bước tạo spec/plan/code cho đến khi đã resolve và nạp xong nội dung của các skill đó.
- **Lý do**: Tách bước generate (script/CI) khỏi bước nạp (agent), giúp agent độc lập với Cursor hay tool khác.

### II. Cơ chế Resolve Skill qua Location (No Missing)
Không được sử dụng đường dẫn "cứng" (hard-coded) để truy cập skill.

- **Quy tắc**: Khi đã xác định được `skills: NAME_SKILL`, assistant phải:
  1) Tra cứu `NAME_SKILL` trong XML metadata (đã nạp từ bước I) để lấy thuộc tính `location`.
  2) Đọc file định nghĩa thực tế tại `{location}` (chính là file `SKILL.md`).
  3) Chỉ nạp thêm các tài liệu tham chiếu (`references/*`, `assets/templates/*`) khi cần (load on demand).
- **Tự kiểm (Self-audit)**: Trước khi bắt đầu tạo/ghi spec hoặc plan, agent PHẢI liệt kê ngắn gọn trong nội bộ phiên làm việc các skill đã được nạp (tên skill + đường dẫn `SKILL.md` đã đọc). Nếu còn skill nào trong `skills:` mà chưa đọc được `SKILL.md`, PHẢI dừng lại và xử lý trước.
- **Lý do**: Cho phép cấu trúc thư mục skills linh hoạt mà không làm gãy các tham chiếu trong specs.

### III. Quy tắc Ngôn ngữ (Language Policy)
Tất cả các tệp tin, tài liệu và phản hồi được sinh ra bởi AI PHẢI sử dụng **Tiếng Việt**.
- **Ngoại lệ**: Các từ chuyên ngành kỹ thuật (ví dụ: "Controller", "Dependency Injection", "React Component", "Entity Framework", "Hook", "State", v.v.) có thể giữ nguyên tiếng Anh để đảm bảo tính chính xác và phổ biến.
- **Lý do**: Tối ưu hóa sự hiểu biết cho đội ngũ phát triển bản địa trong khi vẫn duy trì tính chuyên nghiệp kỹ thuật.

### IV. Kiến trúc Full-Stack .NET
Dự án tuân thủ kiến trúc **Clean Architecture** cho .NET Full-Stack:

- **Backend**: ASP.NET Core Web API với pattern Controller → Service → Repository
- **Frontend**: React JS (TypeScript) với Vite, pattern Component-based + Hooks
- **Database**: Entity Framework Core với Code-First Migration
- **Authentication**: ASP.NET Core Identity + JWT Bearer Token
- **Quy tắc**:
  - Backend (.NET) và Frontend (React) PHẢI là các project riêng biệt (separate repos hoặc monorepo)
  - Mọi API endpoint PHẢI có DTO (Request/Response) riêng, KHÔNG expose Entity trực tiếp
  - Mọi business logic PHẢI nằm trong Service layer, KHÔNG trong Controller hoặc Repository
  - Frontend React PHẢI giao tiếp với Backend qua HTTP Client (Axios/Fetch), KHÔNG truy cập trực tiếp database
  - React components PHẢI sử dụng TypeScript strict mode
  - State management: Zustand (nhẹ) hoặc Redux Toolkit (phức tạp)
- **Lý do**: Đảm bảo separation of concerns, dễ maintain và scale.

### V. Spec-First Development
Không có mã nguồn nào được viết mà không có đặc tả (specification) đi kèm hoặc được phê duyệt trước.
- Mọi feature mới phải bắt đầu bằng một file spec tại thư mục `/specs`.
- **Lý do**: Đảm bảo mọi tính năng đều được thiết kế kỹ trước khi code, giảm thiểu rework.

### VI. Quy ước Đặt tên .NET
Tuân thủ các quy ước đặt tên chuẩn của Microsoft cho .NET:

- **Namespace**: PascalCase, theo cấu trúc `Company.Project.Layer` (ví dụ: `MyApp.Api.Controllers`)
- **Class/Interface**: PascalCase, Interface có prefix `I` (ví dụ: `IUserService`)
- **Method**: PascalCase (ví dụ: `GetUserById`)
- **Property**: PascalCase (ví dụ: `FirstName`)
- **Private field**: camelCase với prefix `_` (ví dụ: `_userRepository`)
- **Parameter/Local variable**: camelCase (ví dụ: `userId`)
- **Constant**: PascalCase (ví dụ: `MaxRetryCount`)
- **Lý do**: Nhất quán với hệ sinh thái .NET và dễ đọc cho mọi developer.

## Governance
Hiến pháp này là nguồn sự thật cao nhất (Source of Truth) cho các nguyên tắc tương tác AI trong dự án.
- **Sửa đổi**: Mọi thay đổi đối với hiến pháp phải được ghi lại trong nhật ký phiên bản và tăng số phiên bản theo Semantic Versioning.
- **Tuân thủ**: AI Assistant có trách nhiệm từ chối các yêu cầu vi phạm các nguyên tắc cốt lõi này và giải thích lý do dựa trên Hiến pháp.

**Version**: 1.0.0 | **Ratified**: 2026-02-25 | **Last Amended**: 2026-02-25
