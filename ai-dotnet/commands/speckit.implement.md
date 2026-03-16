---
description: Thực thi kế hoạch triển khai bằng cách xử lý và thực thi tất cả các tác vụ được định nghĩa trong tasks.md
---

## Đầu vào của người dùng

```text
$ARGUMENTS
```

Bạn **BẮT BUỘC** phải xem xét đầu vào của người dùng trước khi tiếp tục (nếu không rỗng).

## Dàn ý

1. Chạy script kiểm tra điều kiện tiên quyết từ thư mục gốc repo:
   - **PowerShell**: `ai-dotnet/scripts/powershell/check-prerequisites.ps1 -Json -RequireTasks -IncludeTasks`
   - **Bash**: `ai-dotnet/scripts/bash/check-prerequisites.sh --json --require-tasks --include-tasks`
   
   Phân tích JSON để lấy FEATURE_DIR và AVAILABLE_DOCS. Tất cả đường dẫn phải là đường dẫn tuyệt đối.

2. **Kiểm tra trạng thái checklist** (nếu FEATURE_DIR/checklists/ tồn tại):
   - Quét tất cả tệp checklist trong thư mục checklists/
   - Với mỗi checklist, đếm: Tổng mục, Hoàn thành, Chưa hoàn thành
   - Tạo bảng trạng thái:

     ```text
     | Checklist   | Tổng | Hoàn thành | Chưa hoàn thành | Trạng thái |
     |-------------|------|------------|------------------|------------|
     | api.md      | 12   | 12         | 0                | ✓ PASS     |
     | react-ui.md | 8    | 5          | 3                | ✗ FAIL     |
     | security.md | 6    | 6          | 0                | ✓ PASS     |
     ```

   - **Nếu có checklist chưa hoàn thành**: DỪNG LẠI và hỏi người dùng
   - **Nếu tất cả hoàn thành**: Tự động tiếp tục

3. Tải và phân tích ngữ cảnh triển khai:
   - **BẮT BUỘC**: Đọc tasks.md để lấy danh sách tác vụ và kế hoạch thực thi
   - **BẮT BUỘC**: Đọc plan.md để lấy tech stack .NET, kiến trúc Clean Architecture, và cấu trúc Solution
   - **NẾU TỒN TẠI**: Đọc data-model.md để lấy Entity EF Core và mối quan hệ
   - **NẾU TỒN TẠI**: Đọc contracts/ để lấy đặc tả API
   - **NẾU TỒN TẠI**: Đọc research.md để lấy quyết định kỹ thuật
   - **NẾU TỒN TẠI**: Đọc quickstart.md để lấy kịch bản tích hợp

4. **Xác minh thiết lập dự án .NET**:
   - Kiểm tra .NET SDK version: `dotnet --version`
   - Tạo/xác minh .gitignore với các mẫu .NET:
     - `bin/`, `obj/`, `*.user`, `*.suo`, `packages/`, `.vs/`, `*.DotSettings.user`
     - `appsettings.Development.json`, `appsettings.Local.json`
   - Tạo/xác minh .dockerignore (nếu có Docker):
     - `**/bin/`, `**/obj/`, `**/.vs/`, `**/node_modules/`
   - Xác minh Solution file (.sln) tồn tại

5. Phân tích cấu trúc tasks.md và trích xuất:
   - Các giai đoạn tác vụ: Setup, Foundation, User Stories, Polish
   - Phụ thuộc tác vụ: tuần tự vs song song [P]
   - Chi tiết tác vụ: ID, mô tả, đường dẫn tệp

6. Thực thi triển khai theo kế hoạch tác vụ:
   - **Thực thi theo từng giai đoạn**: Hoàn thành từng giai đoạn trước khi chuyển tiếp
   - **Tôn trọng phụ thuộc**: Tác vụ tuần tự theo thứ tự, [P] có thể chạy cùng
   - **Quy tắc .NET cụ thể**:
     - Tạo Solution trước → Projects → NuGet packages → Code
     - Entity/Domain layer trước → Infrastructure → Application → API → React Frontend
     - Migration phải chạy sau khi Entity và DbContext hoàn thành
     - React components phải tạo sau khi API endpoints sẵn sàng

7. **Lệnh .NET thường dùng trong triển khai**:

   ```bash
   # Tạo Solution
   dotnet new sln -n MyApp
   
   # Tạo Projects
   dotnet new webapi -n MyApp.Api -o src/Api
   dotnet new classlib -n MyApp.Domain -o src/Domain
   dotnet new classlib -n MyApp.Application -o src/Application
   dotnet new classlib -n MyApp.Infrastructure -o src/Infrastructure
   # Tạo React Frontend (trong thư mục client/)
   npm create vite@latest client -- --template react-ts
   
   # Thêm Projects vào Solution
   dotnet sln add src/Api/MyApp.Api.csproj
   
   # Thêm tham chiếu giữa Projects
   dotnet add src/Api/MyApp.Api.csproj reference src/Application/MyApp.Application.csproj
   
   # Cài NuGet packages
   dotnet add src/Infrastructure package Microsoft.EntityFrameworkCore.SqlServer
   
   # Chạy Migration
   dotnet ef migrations add InitialCreate -p src/Infrastructure -s src/Api
   dotnet ef database update -p src/Infrastructure -s src/Api
   
   # Build & Run
   dotnet build
   dotnet run --project src/Api
   
   # Chạy React Frontend
   cd client
   npm install
   npm run dev
   ```

8. Theo dõi tiến trình và xử lý lỗi:
   - Báo cáo tiến trình sau mỗi tác vụ hoàn thành
   - Đánh dấu tác vụ hoàn thành `[X]` trong tasks.md
   - Dừng nếu tác vụ không song song thất bại
   - Cung cấp thông báo lỗi rõ ràng

9. Xác thực hoàn thành:
   - Xác minh tất cả tác vụ đã hoàn thành
   - Kiểm tra `dotnet build` thành công
   - Xác nhận triển khai khớp với spec
