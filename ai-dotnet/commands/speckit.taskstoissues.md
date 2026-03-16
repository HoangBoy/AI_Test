---
description: Chuyển đổi các tác vụ hiện có thành các GitHub issue có thể thực thi, được sắp xếp theo thứ tự phụ thuộc.
tools: ['github/github-mcp-server/issue_write']
---

## Đầu vào của người dùng

```text
$ARGUMENTS
```

Bạn **BẮT BUỘC** phải xem xét đầu vào của người dùng trước khi tiếp tục (nếu không rỗng).

## Dàn ý

1. Chạy script kiểm tra điều kiện tiên quyết:
   - **PowerShell**: `ai-dotnet/scripts/powershell/check-prerequisites.ps1 -Json -RequireTasks -IncludeTasks`
   - **Bash**: `ai-dotnet/scripts/bash/check-prerequisites.sh --json --require-tasks --include-tasks`
   
   Trích xuất đường dẫn đến **tasks**.

2. Lấy Git remote:

```bash
git config --get remote.origin.url
```

> [!CAUTION]
> CHỈ TIẾP TỤC NẾU REMOTE LÀ URL GITHUB

3. Đối với mỗi tác vụ trong danh sách, sử dụng GitHub MCP server để tạo issue mới.

> [!CAUTION]
> KHÔNG TẠO ISSUES TRONG CÁC REPOSITORY KHÔNG KHỚP VỚI REMOTE URL

4. Mỗi issue bao gồm:
   - **Title**: `[TaskID] Mô tả tác vụ`
   - **Body**: Chi tiết triển khai, đường dẫn tệp, phụ thuộc
   - **Labels**: `phase-setup`, `phase-foundation`, `user-story-N`, `parallel`, `backend`, `frontend`
   - **Milestone**: Tên tính năng từ spec.md

5. Tạo issue dependencies (nếu GitHub hỗ trợ):
   - Liên kết tác vụ phụ thuộc
   - Ghi chú thứ tự thực thi trong body
