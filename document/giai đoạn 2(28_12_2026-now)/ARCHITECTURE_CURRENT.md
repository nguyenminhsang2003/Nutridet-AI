# Kiến trúc hiện tại — Giai đoạn 2

```text
Angular Web / Flutter tương lai
            ↓ JWT + API v1
ASP.NET Core .NET 8
            ↓
Controller
            ↓
ApplicationFacade
            ↓
ScanImageService / LedgerService / DebtEngineService
            ↓
Gemini provider + Repositories
            ↓
PostgreSQL
```

Agent tương lai đi qua:

```text
Agent runtime → IAgentToolBoundary → IApplicationFacade → Services → Repositories
```

## Lớp chính

- `Controllers/`: HTTP, auth claim, status code.
- `Application/`: use-case facade và Agent boundary.
- `Services/`: scan, confirmation, ledger, Debt Engine, AI provider.
- `Repositories/`: PostgreSQL/EF và ownership queries.
- `DTO/`: API contracts.
- `Migrations/`: schema history và migration source.

## Scan workflow

```text
processing
→ structured AI extraction
→ needs_confirmation nếu thiếu field cốt lõi
→ confirm/reject
→ OutputNutrition + Visual + Exercise + DebtResult
→ completed/rejected
```

Lỗi provider/workflow chuyển sang `failed` kèm failure reason.

## Nguyên tắc Giai đoạn 2

- Business logic dinh dưỡng nằm ở backend.
- Agent không gọi EF/repository trực tiếp.
- Rule Debt Engine có version.
- Mỗi client dùng cùng API v1 contract.
