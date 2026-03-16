---
description: Xác định các phần chưa được đặc tả đủ trong spec tính năng hiện tại bằng cách hỏi tối đa 5 câu hỏi làm rõ có tính mục tiêu cao và ghi các câu trả lời trở lại vào spec.
handoffs:
  - label: Lập kế hoạch kỹ thuật
    agent: speckit.plan
    prompt: Tạo plan cho spec. Tôi đang xây dựng với .NET...
---

## Đầu vào của người dùng

```text
$ARGUMENTS
```

Bạn **BẮT BUỘC** phải xem xét đầu vào của người dùng trước khi tiếp tục (nếu không rỗng).

## Dàn ý

Mục tiêu: Phát hiện và giảm mơ hồ hoặc các điểm quyết định còn thiếu trong đặc tả tính năng đang hoạt động và ghi các nội dung làm rõ trực tiếp vào tệp spec.

Lưu ý: Quy trình làm rõ này được kỳ vọng chạy (và hoàn tất) TRƯỚC khi gọi `/speckit.plan`. Nếu người dùng nêu rõ họ bỏ qua bước làm rõ, bạn có thể tiếp tục, nhưng phải cảnh báo rằng rủi ro làm lại ở bước sau sẽ tăng.

Các bước thực thi:

1. Chạy script kiểm tra điều kiện tiên quyết từ thư mục gốc repo **một lần**:
   - **PowerShell**: `ai-dotnet/scripts/powershell/check-prerequisites.ps1 -Json -PathsOnly`
   - **Bash**: `ai-dotnet/scripts/bash/check-prerequisites.sh --json --paths-only`
   
   Parse JSON payload fields: `FEATURE_DIR`, `FEATURE_SPEC`, `IMPL_PLAN`, `TASKS`.
   Nếu JSON parsing thất bại, hủy bỏ và hướng dẫn người dùng chạy lại `/speckit.specify`.

2. Tải file spec hiện tại. Thực hiện quét mơ hồ & độ phủ có cấu trúc theo taxonomy sau. Với mỗi danh mục, đánh dấu: Clear / Partial / Missing.

   Phạm vi Chức năng & Hành vi:
   - Mục tiêu người dùng chính & tiêu chí thành công
   - Khai báo ngoài phạm vi rõ ràng
   - Phân biệt vai trò / personas

   Domain & Mô hình Dữ liệu:
   - Entities, attributes, relationships
   - Quy tắc định danh & tính duy nhất
   - Vòng đời/chuyển trạng thái
   - Giả định khối lượng / quy mô dữ liệu

   Tương tác & Luồng UX:
   - Hành trình người dùng quan trọng
   - Trạng thái lỗi/rỗng/đang tải
   - Ghi chú khả năng truy cập hoặc bản địa hóa

   Thuộc tính Chất lượng Phi chức năng:
   - Hiệu năng (latency, throughput)
   - Khả năng mở rộng
   - Độ tin cậy & tính khả dụng
   - Khả năng quan sát (logging, metrics, tracing)
   - Bảo mật & riêng tư (authN/Z, bảo vệ dữ liệu)
   - Ràng buộc tuân thủ / quy định (nếu có)

   Tích hợp & Phụ thuộc Bên ngoài:
   - Dịch vụ/API bên ngoài và chế độ lỗi
   - Định dạng import/export dữ liệu
   - Giả định giao thức/versioning

   Edge Cases & Xử lý Lỗi:
   - Kịch bản tiêu cực
   - Rate limiting / throttling
   - Giải quyết xung đột (ví dụ: concurrent edits)

   Ràng buộc & Đánh đổi:
   - Ràng buộc kỹ thuật (.NET 8+, SQL Server, Azure, v.v.)
   - Đánh đổi rõ ràng hoặc phương án bị loại bỏ

   Thuật ngữ & Tính nhất quán:
   - Thuật ngữ chính quy
   - Từ đồng nghĩa cần tránh / thuật ngữ không dùng

3. Tạo (nội bộ) hàng đợi câu hỏi ưu tiên (tối đa 5). KHÔNG xuất tất cả cùng lúc. Ràng buộc:
    - Tối đa 10 câu hỏi trong toàn phiên.
    - Mỗi câu hỏi phải trả lời được bằng:
       - Lựa chọn ngắn (2-5 phương án), HOẶC
       - Một từ/cụm ngắn (<=5 từ)
    - Chỉ bao gồm câu hỏi có tác động đến kiến trúc, data model, phân tách task, thiết kế test, UX, hoặc tuân thủ.

4. Vòng lặp hỏi tuần tự (interactive):
    - Trình bày ĐÚNG MỘT câu hỏi mỗi lần.
    - Sau mỗi câu trả lời, cập nhật spec ngay lập tức.
    - Sau khi hoàn thành, tóm tắt các thay đổi đã thực hiện.
