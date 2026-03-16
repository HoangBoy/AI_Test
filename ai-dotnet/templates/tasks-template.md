---
description: "Template danh sách công việc cho triển khai tính năng .NET Full-Stack"
---

# Công việc: [TÊN TÍNH NĂNG]

**Đầu vào**: Tài liệu thiết kế từ `/specs/[###-tên-tính-năng]/`
**Điều kiện tiên quyết**: plan.md (bắt buộc), spec.md (bắt buộc cho user stories)
**Kiểm thử**: TÙY CHỌN - chỉ bao gồm nếu được yêu cầu rõ ràng.
**Tổ chức**: Các công việc được nhóm theo user story.

## Định dạng: `[ID] [P?] [Story] Mô tả`

- **[P]**: Có thể chạy song song
- **[Story]**: User story mà task thuộc về (US1, US2, ...)
- Bao gồm đường dẫn file chính xác

## Quy ước Đường dẫn .NET

- **Solution root**: `./`
- **Backend API**: `src/Api/`
- **Application (Services)**: `src/Application/`
- **Domain (Entities)**: `src/Domain/`
- **Infrastructure (Data)**: `src/Infrastructure/`
- **Frontend (React)**: `client/src/`
- **Tests**: `tests/`

<!--
  ============================================================================
  QUAN TRỌNG: Các task bên dưới CHỈ LÀ MẪU cho mục đích minh họa.
  Lệnh /speckit.tasks PHẢI thay thế bằng task thực tế.
  ============================================================================
-->

## Giai đoạn 1: Thiết lập (Hạ tầng Dùng chung)

**Mục đích**: Khởi tạo Solution và cấu trúc Clean Architecture

- [ ] T001 Tạo Solution file và các Projects theo Clean Architecture
- [ ] T002 [P] Cài đặt NuGet packages cho tất cả projects
- [ ] T003 [P] Cấu hình .gitignore cho .NET

---

## Giai đoạn 2: Nền tảng (Điều kiện Tiên quyết Chặn)

**Mục đích**: Hạ tầng cốt lõi PHẢI hoàn thành trước khi user story nào có thể triển khai

- [ ] T004 Tạo BaseEntity và common interfaces tại src/Domain/Common/
- [ ] T005 [P] Cấu hình AppDbContext tại src/Infrastructure/Data/AppDbContext.cs
- [ ] T006 [P] Triển khai Generic Repository tại src/Infrastructure/Repositories/
- [ ] T007 [P] Triển khai UnitOfWork tại src/Infrastructure/Data/UnitOfWork.cs
- [ ] T008 Cấu hình Exception Handling Middleware tại src/Api/Middleware/
- [ ] T009 [P] Cấu hình Serilog logging
- [ ] T010 [P] Cấu hình FluentValidation
- [ ] T011 [P] Cấu hình AutoMapper
- [ ] T012 Cấu hình JWT Authentication và Authorization
- [ ] T013 Cấu hình DI registration (Extension Methods)
- [ ] T014 Cấu hình Program.cs (Middleware Pipeline)
- [ ] T015 Tạo Initial Migration và apply vào database

**Điểm kiểm tra**: `dotnet build` thành công, API khởi động được

---

## Giai đoạn 3: User Story 1 - [Tiêu đề] (Ưu tiên: P1) 🎯 MVP

**Mục tiêu**: [Mô tả ngắn]

**Kiểm thử Độc lập**: [Cách xác minh]

### Backend - User Story 1

- [ ] T016 [P] [US1] Tạo Entity tại src/Domain/Entities/
- [ ] T017 [P] [US1] Tạo Enum (nếu có) tại src/Domain/Enums/
- [ ] T018 [P] [US1] Tạo Entity Configuration tại src/Infrastructure/Data/Configurations/
- [ ] T019 [US1] Tạo Migration cho Entity mới
- [ ] T020 [P] [US1] Tạo Repository Interface tại src/Domain/Interfaces/
- [ ] T021 [P] [US1] Tạo Repository Implementation tại src/Infrastructure/Repositories/
- [ ] T022 [P] [US1] Tạo Request DTOs tại src/Application/DTOs/Requests/
- [ ] T023 [P] [US1] Tạo Response DTOs tại src/Application/DTOs/Responses/
- [ ] T024 [P] [US1] Tạo FluentValidation Validator tại src/Application/Validators/
- [ ] T025 [P] [US1] Tạo AutoMapper Profile tại src/Application/Mappings/
- [ ] T026 [US1] Tạo Service Interface tại src/Application/Interfaces/
- [ ] T027 [US1] Tạo Service Implementation tại src/Application/Services/
- [ ] T028 [US1] Tạo Controller tại src/Api/Controllers/

### Frontend (React) - User Story 1

- [ ] T029 [P] [US1] Tạo API Service (Axios/Fetch wrapper) tại client/src/services/
- [ ] T030 [P] [US1] Tạo List Page component tại client/src/pages/
- [ ] T031 [P] [US1] Tạo Detail Page component tại client/src/pages/
- [ ] T032 [P] [US1] Tạo Create/Edit Form component tại client/src/pages/
- [ ] T033 [P] [US1] Tạo Shared Components tại client/src/components/
- [ ] T034 [US1] Thêm CSS/Styling cho components

**Điểm kiểm tra**: User Story 1 hoạt động end-to-end (API + React UI)

---

## Giai đoạn 4: User Story 2 - [Tiêu đề] (Ưu tiên: P2)

**Mục tiêu**: [Mô tả]

### Backend - User Story 2

- [ ] T035 [P] [US2] ...

### Frontend - User Story 2

- [ ] T040 [P] [US2] ...

---

## Giai đoạn cuối: Hoàn thiện & Xuyên suốt

- [ ] T050 Kiểm tra và bổ sung logging cho tất cả services
- [ ] T051 [P] Cấu hình CORS cho React frontend
- [ ] T052 [P] Tạo health check endpoint
- [ ] T053 [P] Cấu hình Swagger/OpenAPI documentation
- [ ] T054 Review exception handling toàn bộ
- [ ] T055 [P] Tạo Dockerfile (nếu cần)
- [ ] T056 Kiểm tra `dotnet build` và `dotnet test` thành công

---

## Phụ thuộc

```text
Giai đoạn 1 (Setup) → Giai đoạn 2 (Foundation) → Giai đoạn 3+ (User Stories) → Giai đoạn cuối (Polish)
```

## Chiến lược Triển khai

1. **MVP**: User Story 1 (P1) - Backend + Frontend hoạt động end-to-end
2. **Iteration 2**: User Story 2 (P2)
3. **Polish**: Logging, documentation, Docker, health checks
