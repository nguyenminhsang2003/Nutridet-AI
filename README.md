# NutriDebt AI — Giai đoạn 2

Giai đoạn 1 đã kết thúc dang dở; hiện repository đang bước vào **Giai đoạn 2: dọn nền tảng, chuẩn hóa contract và chuẩn bị Agent**.

NutriDebt AI là ứng dụng sức khỏe dùng AI để biến dữ liệu dinh dưỡng thành các chỉ số dễ cảm nhận như sugar cubes, workout debt và Health Damage Score. Mục tiêu là giúp người dùng hiểu “chi phí” của lựa chọn thực phẩm và hình thành thay đổi hành vi nhỏ, thay vì chỉ hiển thị calories.

## Trạng thái hiện tại

- **Backend:** ASP.NET Core .NET 8, PostgreSQL, EF Core/Npgsql.
- **Web:** Angular hiện có source và đang được giữ làm client chính trong giai đoạn hardening.
- **Mobile:** thư mục định hướng, chưa có source app thực tế.
- **AI:** Gemini multimodal extract nutrition có structured result, prompt/model metadata và scan status.
- **Debt Engine:** business logic backend, có rule version và lưu `DebtResult` theo scan.
- **Agent:** đã chuẩn bị `ApplicationFacade` và `IAgentToolBoundary`; chưa triển khai Agent runtime.
- **Flutter:** chưa rewrite. Chỉ làm prototype sau khi backend/API/Agent ổn định.

## Cấu trúc

```text
Nutridet-AI/
├── document/                 # Product, architecture, MVP và tài liệu vận hành
├── nutridet-ai-api/          # ASP.NET Core backend + PostgreSQL/EF
├── nutridet-ai-web/          # Angular Web client
├── nutridet-ai-mobile/       # Placeholder cho Flutter mobile/web tương lai
├── PROJECT_TASK_PLAN.md      # File công việc còn lại và phân task duy nhất
└── CLEANUP_NOTES.md          # Ghi chú dọn dẹp, file generated và việc cần thao tác tay
```

## Luồng hiện tại

```text
Angular Web
    ↓ JWT + multipart image
ASP.NET Core API v1
    ↓
ApplicationFacade
    ↓
Gemini structured extraction
    ↓
Nutrition validation
    ├── thiếu field cốt lõi → needs_confirmation
    └── đủ dữ liệu → Debt Engine + Visual + Exercise
    ↓
PostgreSQL
    ├── OutputNutrition
    └── DebtResult + RuleVersion
```

## Tài liệu bắt đầu

- [Tài liệu dự án](document/README.md)
- [Kiến trúc hiện tại](<document/giai đoạn 2(28_12_2026-now)/ARCHITECTURE_CURRENT.md>)
- [API v1 và contract](<document/giai đoạn 2(28_12_2026-now)/API_AND_WORK_PLAN.md>)
- [Mức sẵn sàng cho Agent](<document/giai đoạn 2(28_12_2026-now)/API_AND_WORK_PLAN.md>)
- [API contract backend](nutridet-ai-api/API_CONTRACT.md)
- [API error contract](nutridet-ai-api/API_ERRORS.md)
- [API validation](nutridet-ai-api/API_VALIDATION.md)
- [Debt Engine rules](nutridet-ai-api/DEBT_ENGINE_RULES.md)
- [Kế hoạch công việc còn lại](PROJECT_TASK_PLAN.md)
- [Ghi chú dọn dẹp](CLEANUP_NOTES.md)

## Nguyên tắc phát triển

1. Ổn định backend và dữ liệu trước khi thêm Agent.
2. LLM chỉ extract/điều phối; business logic nằm ở backend.
3. Mọi dữ liệu phải được giới hạn theo user từ JWT server-side.
4. Mọi thay đổi Debt Engine phải đổi `RuleVersion`.
5. Không để Agent truy cập trực tiếp EF/Repository.
6. Không coi Health Damage Score là chẩn đoán y khoa.
7. Không chạy build/test/migration trong phiên chỉnh sửa nếu chưa được yêu cầu; người phụ trách môi trường chạy bước xác minh sau khi merge.
