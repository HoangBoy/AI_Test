---
description: Tạo hoặc cập nhật hiến pháp dự án từ các nguyên tắc do người dùng cung cấp (hoặc tương tác), đồng thời đảm bảo mọi template phụ thuộc luôn đồng bộ.
handoffs:
  - label: Xây dựng Specification
    agent: speckit.specify
    prompt: Triển khai bản đặc tả tính năng dựa trên hiến pháp đã cập nhật. Tôi muốn xây...
---

## Đầu vào của người dùng

```text
$ARGUMENTS
```

Bạn **BẮT BUỘC** phải cân nhắc đầu vào của người dùng trước khi tiếp tục (nếu không rỗng).

## Dàn ý

Bạn đang cập nhật hiến pháp dự án tại `ai-dotnet/memory/constitution.md`. Tệp này chứa các nguyên tắc cốt lõi cho dự án .NET Full-Stack. Nhiệm vụ:

- (a) thu thập/suy ra các giá trị cụ thể,
- (b) cập nhật hiến pháp chính xác,
- (c) lan truyền (propagate) mọi sửa đổi sang các artifact phụ thuộc.

Luồng thực thi:

1. Tải hiến pháp hiện tại tại `ai-dotnet/memory/constitution.md`.
   - Xác định mọi placeholder token.

2. Thu thập/suy ra giá trị:
   - Từ đầu vào người dùng hoặc ngữ cảnh repo.
   - `CONSTITUTION_VERSION` tăng theo semantic versioning:
     - MAJOR: Thay đổi không tương thích ngược
     - MINOR: Thêm nguyên tắc/mục mới
     - PATCH: Làm rõ, sửa lỗi

3. Soạn nội dung hiến pháp đã cập nhật:
   - Đảm bảo mỗi Principle có tên, quy tắc, và rationale.
   - Đảm bảo Governance liệt kê quy trình sửa đổi.

4. Checklist lan truyền tính nhất quán:
   - Đọc `ai-dotnet/templates/plan-template.md` → kiểm tra Constitution Check
   - Đọc `ai-dotnet/templates/spec-template.md` → kiểm tra scope
   - Đọc `ai-dotnet/templates/tasks-template.md` → kiểm tra phân loại task
   - Đọc các command files → kiểm tra tham chiếu

5. Tạo "Sync Impact Report" (HTML comment đầu file).

6. Xác thực: không còn token chưa giải thích, version khớp, ngày ISO.

7. Ghi hiến pháp trở lại `ai-dotnet/memory/constitution.md`.

8. Xuất summary: version mới, lý do, commit message gợi ý.

### Quy tắc ngôn ngữ đầu ra

- Tất cả tài liệu **phải luôn là tiếng Việt**.
