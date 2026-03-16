---
name: agent-skills-creation
description: Hướng dẫn tạo Agent Skills theo chuẩn agentskills.io. Sử dụng khi cần tạo skill mới cho AI agent, đóng gói kiến thức/quy trình thành skill tái sử dụng, hoặc cần hiểu về cấu trúc và format của Agent Skills.
license: MIT
metadata:
  author: dotnet-team
  version: "1.0"
  source: https://agentskills.io/specification
---

# Agent Skills Creation Guide

Skill này cung cấp hướng dẫn để tạo các Agent Skills theo chuẩn https://agentskills.io/specification.

## Khi nào sử dụng

- Cần tạo skill mới cho AI agent
- Muốn đóng gói kiến thức hoặc quy trình thành skill tái sử dụng
- Cần tham khảo format và cấu trúc chuẩn của Agent Skills

## Cấu trúc thư mục

```
skill-name/
├── SKILL.md          # Bắt buộc - File chính chứa hướng dẫn
├── scripts/          # Tùy chọn - Các script hỗ trợ
├── references/       # Tùy chọn - Tài liệu tham khảo
└── assets/           # Tùy chọn - Templates, hình ảnh, data files
    └── templates/    # Code templates
```

## Định dạng SKILL.md

### 1. Frontmatter (Bắt buộc)

```yaml
---
name: skill-name
description: Mô tả skill làm gì và khi nào nên dùng (1-1024 ký tự)
license: MIT
metadata:
  author: example-org
  version: "1.0"
---
```

### 2. Nội dung SKILL.md

```markdown
# Tên Skill

## Khi nào sử dụng
- Liệt kê các trường hợp sử dụng

## Available references (load on demand)
- Liệt kê và mô tả từng reference file

## Task → References mapping
- Map nhiệm vụ → file tham khảo cần đọc
```

### 3. Quy tắc đặt tên

- 1-64 ký tự
- Chỉ dùng: a-z, 0-9, dấu gạch nối (-)
- Bắt đầu bằng chữ cái
- Không kết thúc bằng gạch nối
