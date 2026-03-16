---
description: Thực hiện phân tích tính nhất quán và chất lượng giữa các artifact (không phá huỷ) trên spec.md, plan.md và tasks.md sau khi đã tạo tasks.
---

## Đầu vào của người dùng

```text
$ARGUMENTS
```

Bạn **BẮT BUỘC** phải xem xét đầu vào của người dùng trước khi tiếp tục (nếu không rỗng).

## Mục tiêu

Xác định các điểm không nhất quán, trùng lặp, mơ hồ và các mục chưa được đặc tả đủ giữa 3 artifact cốt lõi (`spec.md`, `plan.md`, `tasks.md`) trước khi triển khai. Lệnh này CHỈ được chạy sau khi `/speckit.tasks` đã tạo ra `tasks.md` đầy đủ.

## Ràng buộc vận hành

**CHỈ ĐỌC NGHIÊM NGẶT**: **Không** được chỉnh sửa bất kỳ tệp nào. Xuất ra một báo cáo phân tích có cấu trúc.

**Thẩm quyền của Hiến pháp**: Hiến pháp dự án (`ai-dotnet/memory/constitution.md`) là **không thể thương lượng**. Xung đột với hiến pháp mặc định là CRITICAL.

## Các bước thực thi

### 1. Khởi tạo ngữ cảnh phân tích

Chạy script kiểm tra điều kiện tiên quyết từ thư mục gốc repo:
- **PowerShell**: `ai-dotnet/scripts/powershell/check-prerequisites.ps1 -Json -RequireTasks -IncludeTasks`
- **Bash**: `ai-dotnet/scripts/bash/check-prerequisites.sh --json --require-tasks --include-tasks`

Tính toán đường dẫn tuyệt đối: SPEC, PLAN, TASKS.

### 2. Tải Artifacts

**Từ spec.md:** Tổng quan, Yêu cầu chức năng/phi chức năng, User Stories, Trường hợp ngoại lệ
**Từ plan.md:** Kiến trúc .NET (Clean Architecture), NuGet packages, Cấu trúc Solution, Mô hình dữ liệu EF Core
**Từ tasks.md:** ID tác vụ, Mô tả, Nhóm giai đoạn, Marker [P], Đường dẫn .cs/.tsx
**Từ hiến pháp:** Tải `ai-dotnet/memory/constitution.md` để xác thực nguyên tắc

### 3. Xây dựng Mô hình Ngữ nghĩa

- **Danh mục yêu cầu**: Mỗi yêu cầu với key ổn định
- **Danh mục user story**: Các hành động với tiêu chí chấp nhận
- **Ánh xạ độ phủ tác vụ**: Map mỗi tác vụ tới yêu cầu
- **Bộ quy tắc hiến pháp**: Trích xuất MUST/SHOULD từ constitution

### 4. Các lần phát hiện

#### A. Phát hiện trùng lặp
- Yêu cầu gần trùng lặp

#### B. Phát hiện mơ hồ
- Tính từ mơ hồ thiếu tiêu chí đo lường
- Placeholder chưa giải quyết (TODO, ???)

#### C. Chưa đặc tả đủ
- Yêu cầu thiếu kết quả đo lường
- User stories thiếu tiêu chí chấp nhận

#### D. Căn chỉnh Hiến pháp
- Xung đột với nguyên tắc MUST (Clean Architecture, Naming Convention, Spec-First)
- Thiếu separation of concerns (Controller chứa business logic?)

#### E. Khoảng trống độ phủ
- Yêu cầu có 0 tác vụ liên quan
- Tác vụ không có yêu cầu/story ánh xạ

#### F. Không nhất quán .NET cụ thể
- Entity được tham chiếu trong plan nhưng vắng trong spec
- API endpoint không có DTO tương ứng
- React page không có API backend tương ứng
- Service không có Interface (vi phạm DI pattern)
- Migration không khớp với Entity changes

### 5. Gán mức độ nghiêm trọng

- **CRITICAL**: Vi phạm hiến pháp, thiếu artifact cốt lõi, React component gọi DB trực tiếp
- **HIGH**: Entity không có DTO, trùng lặp yêu cầu, thiếu error handling
- **MEDIUM**: Lệch thuật ngữ, thiếu logging, thiếu validation
- **LOW**: Cải thiện câu chữ, naming convention nhỏ

### 6. Tạo báo cáo phân tích

## Báo cáo phân tích đặc tả

| ID | Nhóm | Mức độ | Vị trí | Tóm tắt | Khuyến nghị |
|----|------|--------|--------|---------|-------------|

### 7. Đề xuất hành động tiếp theo

- Nếu có CRITICAL: Khuyến nghị xử lý trước `/speckit.implement`
- Gợi ý lệnh cụ thể

### 8. Đề nghị khắc phục

Hỏi người dùng trước khi áp dụng bất kỳ chỉnh sửa nào.

## Nguyên tắc vận hành

- **KHÔNG BAO GIỜ chỉnh sửa tệp** (phân tích chỉ-đọc)
- **KHÔNG BAO GIỜ bịa ra phần bị thiếu**
- **Ưu tiên vi phạm hiến pháp** (luôn là CRITICAL)
- **Kiểm tra đặc thù .NET**: DI pattern, async/await, middleware pipeline, EF Core relationships
