---
description: Tạo hoặc cập nhật bản đặc tả tính năng từ mô tả tính năng bằng ngôn ngữ tự nhiên.
handoffs:
  - label: Xây dựng Technical Plan
    agent: speckit.plan
    prompt: Tạo kế hoạch cho bản đặc tả. Tôi đang xây với .NET...
  - label: Làm rõ yêu cầu Spec
    agent: speckit.clarify
    prompt: Làm rõ yêu cầu đặc tả
    send: true
---

## Đầu vào của người dùng

```text
$ARGUMENTS
```

Bạn **BẮT BUỘC** phải xem xét đầu vào của người dùng trước khi tiếp tục (nếu không rỗng).

## Dàn ý

Văn bản người dùng gõ sau `/speckit.specify` trong tin nhắn kích hoạt **chính là** mô tả tính năng. Hãy giả định bạn luôn có nó trong hội thoại này ngay cả khi `$ARGUMENTS` xuất hiện theo nghĩa đen bên dưới. Không được yêu cầu người dùng lặp lại trừ khi họ chạy lệnh rỗng.

Với mô tả tính năng đó, hãy làm như sau:

1. **Tạo short name ngắn gọn** (2-4 từ) cho branch:
   - Phân tích mô tả tính năng và trích các từ khóa có ý nghĩa nhất
   - Tạo short name 2-4 từ thể hiện đúng bản chất tính năng
   - Ưu tiên dạng động từ-danh từ khi có thể (ví dụ: "add-user-auth", "fix-payment-bug")
   - Giữ nguyên các thuật ngữ kỹ thuật và chữ viết tắt (OAuth2, API, JWT, v.v.)
   - Ngắn gọn nhưng đủ mô tả để hiểu nhanh nội dung tính năng
   - Ví dụ:
     - "Tôi muốn thêm xác thực người dùng" → "user-auth"
     - "Triển khai OAuth2 cho API" → "oauth2-api-integration"
     - "Tạo dashboard phân tích" → "analytics-dashboard"

2. **Kiểm tra các branch hiện có trước khi tạo branch mới**:

   a. Đầu tiên fetch tất cả remote branch để có thông tin mới nhất:

      ```bash
      git fetch --all --prune
      ```

   b. Tìm số feature lớn nhất trên mọi nguồn đối với short-name:
      - Remote branches: `git ls-remote --heads origin | grep -E 'refs/heads/[0-9]+-<short-name>$'`
      - Local branches: `git branch | grep -E '^[* ]*[0-9]+-<short-name>$'`
      - Thư mục specs: kiểm tra thư mục khớp `specs/[0-9]+-<short-name>`

   c. Xác định số tiếp theo có thể dùng:
      - Trích tất cả số từ cả ba nguồn
      - Tìm số lớn nhất N
      - Dùng N+1 cho số của branch mới

   d. Chạy script tạo feature:
      - **PowerShell**: `ai-dotnet/scripts/powershell/create-new-feature.ps1 -Json -Number 5 -ShortName "user-auth" "Add user authentication"`
      - **Bash**: `ai-dotnet/scripts/bash/create-new-feature.sh --json --number 5 --short-name "user-auth" "Add user authentication"`

   **QUAN TRỌNG**:
   - Kiểm tra đủ cả ba nguồn (remote branches, local branches, specs directories) để tìm số lớn nhất
   - Chỉ match branch/thư mục có đúng pattern short-name
   - Nếu không có branch/thư mục nào với short-name này, bắt đầu từ số 1
   - JSON output sẽ chứa các đường dẫn BRANCH_NAME và SPEC_FILE

3. Tải `ai-dotnet/templates/spec-template.md` để hiểu các section bắt buộc.

4. Thực hiện luồng này:

    1. Parse mô tả người dùng từ Input
       Nếu rỗng: ERROR "Không có mô tả tính năng"
    2. Trích xuất khái niệm chính từ mô tả
       Xác định: tác nhân, hành động, dữ liệu, ràng buộc
    3. Với các điểm chưa rõ:
       - Đưa ra phỏng đoán hợp lý dựa trên ngữ cảnh và tiêu chuẩn .NET
       - Chỉ đánh dấu bằng [NEEDS CLARIFICATION: câu hỏi cụ thể] nếu:
         - Lựa chọn ảnh hưởng đáng kể tới phạm vi hoặc UX
         - Có nhiều cách hiểu hợp lý với hệ quả khác nhau
         - Không có mặc định hợp lý
       - **GIỚI HẠN: Tối đa 3 marker [NEEDS CLARIFICATION]**
       - Ưu tiên làm rõ theo tác động: scope > security/privacy > UX > chi tiết kỹ thuật
    4. Điền mục User Scenarios & Testing
       Nếu không xác định được luồng người dùng: ERROR "Không thể xác định kịch bản người dùng"
    5. Tạo Functional Requirements
       Mỗi requirement phải có thể kiểm thử
       Dùng mặc định hợp lý cho chi tiết chưa nêu (ghi giả định ở mục Assumptions)
    6. Định nghĩa Success Criteria
       Tạo kết quả đo được, độc lập công nghệ
       Gồm cả định lượng (thời gian, hiệu năng, khối lượng) và định tính (hài lòng, hoàn thành tác vụ)
    7. Xác định Key Entities (nếu có dữ liệu)
    8. Trả về: SUCCESS (spec sẵn sàng để lập kế hoạch)

5. Ghi đặc tả vào SPEC_FILE theo cấu trúc template, thay placeholder bằng chi tiết cụ thể suy ra từ mô tả tính năng và giữ nguyên thứ tự section/heading.
