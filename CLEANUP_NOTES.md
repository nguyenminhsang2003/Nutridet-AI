# CLEANUP NOTES — Giai đoạn 2

## Cấu trúc tài liệu cần giữ

```text
document/
├── README.md
├── base/
│   └── Ý tưởng khởi tạo.txt
├── giai đoạn 1(5_2_2026-27_3_2026)/
│   ├── Entity + Attribute.txt
│   ├── MVP Scope.txt
│   └── PHASE_1_ARCHIVE.md
└── giai đoạn 2(28_12_2026-now)/
    ├── README.md
    ├── PHASE_2_SCOPE.md
    ├── ARCHITECTURE_CURRENT.md
    └── API_AND_WORK_PLAN.md
```

## File đã đánh dấu để xóa tay

Các file dưới đây hiện chỉ còn dòng `XÓA FILE NÀY GIÚP TÔI`. Hãy xóa chúng bằng File Explorer sau khi đóng Visual Studio/VS Code:

```text
document/ARCHITECTURE_CURRENT.md
document/API_V1.md
document/AGENT_READINESS.md
document/STATUS_CURRENT.md
document/DATABASE_MIGRATION_GUIDE.md
document/TEAM_HANDOFF.md
document/PHASE_2_SCOPE.md
document/PHASE_1_ARCHIVE.md
document/MVP_CURRENT.md

document/giai đoạn 2(28_12_2026-now)/API_V1.md
document/giai đoạn 2(28_12_2026-now)/AGENT_READINESS.md
document/giai đoạn 2(28_12_2026-now)/DATABASE_MIGRATION_GUIDE.md
document/giai đoạn 2(28_12_2026-now)/STATUS_CURRENT.md
document/giai đoạn 2(28_12_2026-now)/TEAM_HANDOFF.md
document/giai đoạn 2(28_12_2026-now)/MVP_CURRENT.md

nutridet-ai-web/refacter.txt
```

## Folder generated cần xóa tay

Tôi không tự xóa các folder generated vì workspace đã chặn thao tác xóa thư mục. Hãy xóa sau khi đóng ứng dụng đang giữ lock:

```text
.vs/
nutridet-ai-api/nutridet-ai-api/obj/
```

Nếu có:

```text
nutridet-ai-api/nutridet-ai-api/bin/
nutridet-ai-web/node_modules/
nutridet-ai-web/dist/
nutridet-ai-web/.angular/cache/
nutridet-ai-web/coverage/
```

## Không xóa

```text
PROJECT_TASK_PLAN.md
nutridet-ai-api/nutridet-ai-api/Migrations/
nutridet-ai-web/package-lock.json
document/base/Ý tưởng khởi tạo.txt
document/giai đoạn 1(5_2_2026-27_3_2026)/
document/giai đoạn 2(28_12_2026-now)/README.md
document/giai đoạn 2(28_12_2026-now)/PHASE_2_SCOPE.md
document/giai đoạn 2(28_12_2026-now)/ARCHITECTURE_CURRENT.md
document/giai đoạn 2(28_12_2026-now)/API_AND_WORK_PLAN.md
```

## Phạm vi

- Flutter/mobile không thuộc Giai đoạn 2.
- Không có task Flutter trong `PROJECT_TASK_PLAN.md`.
- Angular Web + backend .NET là nền tảng hiện tại.
