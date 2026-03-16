---
description: Tạo tasks.md có thể thực thi ngay, được sắp xếp theo phụ thuộc cho tính năng dựa trên các artifact thiết kế hiện có.
handoffs:
  - label: Phân tích tính nhất quán
    agent: speckit.analyze
    prompt: Chạy phân tích dự án để kiểm tra tính nhất quán
    send: true
  - label: Triển khai dự án
    agent: speckit.implement
    prompt: Bắt đầu triển khai theo từng giai đoạn
    send: true
---

## Đầu vào của người dùng

```text
$ARGUMENTS
```

Bạn **BẮT BUỘC** phải cân nhắc đầu vào của người dùng trước khi tiếp tục (nếu không rỗng).

## Dàn ý

1. **Thiết lập**: Chạy script kiểm tra điều kiện tiên quyết từ thư mục gốc repo:
   - **PowerShell**: `ai-dotnet/scripts/powershell/check-prerequisites.ps1 -Json`
   - **Bash**: `ai-dotnet/scripts/bash/check-prerequisites.sh --json`
   
   Phân tích JSON để lấy FEATURE_DIR và AVAILABLE_DOCS. Tất cả đường dẫn phải là đường dẫn tuyệt đối.

2. **Tải tài liệu thiết kế**: Đọc từ FEATURE_DIR:
   - **Bắt buộc**: plan.md (tech stack, thư viện, cấu trúc), spec.md (user stories kèm mức ưu tiên)
   - **Tùy chọn**: data-model.md (entities EF Core), contracts/ (API endpoints), research.md (quyết định), quickstart.md (kịch bản test)

3. **Thực thi workflow tạo task**:
   - Tải plan.md và trích xuất tech stack .NET, NuGet packages, cấu trúc Solution
   - Tải spec.md và trích xuất user stories kèm mức ưu tiên (P1, P2, P3, ...)
   - Nếu có data-model.md: Trích entities EF Core và map vào user stories
   - Nếu có contracts/: Map API endpoints vào user stories
   - Tạo tasks được tổ chức theo user story (xem Quy tắc tạo Task bên dưới)
   - Tạo dependency graph thể hiện thứ tự hoàn thành
   - Xác thực độ đầy đủ (mỗi user story có đủ task)

4. **Tạo tasks.md**: Dùng `ai-dotnet/templates/tasks-template.md` làm cấu trúc và điền:
   - Phase 1: Setup tasks (tạo Solution, projects, NuGet packages)
   - Phase 2: Foundational tasks (DbContext, Identity, Middleware)
   - Phase 3+: Mỗi phase tương ứng 1 user story
   - Phase cuối: Polish & xuyên suốt

5. **Báo cáo**: Xuất đường dẫn tới tasks.md và tóm tắt.

## Quy tắc tạo Task

**TỐI QUAN TRỌNG**: Tasks **BẮT BUỘC** phải được tổ chức theo user story.

### Định dạng checklist (BẮT BUỘC)

```text
- [ ] [TaskID] [P?] [Story?] Mô tả kèm đường dẫn tệp
```

**Các thành phần**:

1. **Checkbox**: LUÔN bắt đầu bằng `- [ ]`
2. **Task ID**: T001, T002, T003... theo thứ tự thực thi
3. **Marker [P]**: Chỉ thêm nếu task có thể chạy song song
4. **Nhãn [Story]**: [US1], [US2], [US3], ... (bắt buộc cho phase user story)
5. **Mô tả**: Hành động rõ ràng kèm đường dẫn tệp

**Ví dụ cho .NET**:

- ✅ `- [ ] T001 Tạo Solution và các projects theo Clean Architecture`
- ✅ `- [ ] T002 [P] Cài đặt NuGet packages cho tất cả projects`
- ✅ `- [ ] T005 [P] Cấu hình EF Core DbContext tại src/Infrastructure/Data/AppDbContext.cs`
- ✅ `- [ ] T012 [P] [US1] Tạo Entity User tại src/Domain/Entities/User.cs`
- ✅ `- [ ] T014 [US1] Triển khai UserService tại src/Application/Services/UserService.cs`
- ✅ `- [ ] T015 [US1] Tạo UsersController tại src/Api/Controllers/UsersController.cs`
- ✅ `- [ ] T020 [P] [US1] Tạo UserPage component tại client/src/pages/UserPage.tsx`
- ❌ `- [ ] Tạo model User` (thiếu ID và nhãn story)
