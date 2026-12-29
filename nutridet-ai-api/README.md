# NutriDet API

Backend cho NutriDebt AI, dùng ASP.NET Core .NET 8, EF Core/Npgsql và PostgreSQL.

## Trách nhiệm

- Nhận ảnh thực phẩm.
- Gọi Gemini structured extraction.
- Validate nutrition và xử lý `needs_confirmation`.
- Chạy Debt Engine backend.
- Lưu Health Invoice, DebtResult và RuleVersion.
- Cung cấp scan history, Health Invoice detail và Daily Ledger.
- Cung cấp application facade và Agent tool boundary.

## Cấu trúc

```text
Application/       use-case facade + Agent boundary
Configuration/     Debt Engine/provider options
Controllers/       HTTP endpoints + API v1 aliases
DTO/               request/response contracts
Infrastructure/    error/validation middleware
Migrations/        EF migration source
Models/            PostgreSQL domain entities
Repositories/      data access + ownership queries
Services/          scan, ledger, Debt Engine, provider
```

## Contract

- API v1: `../document/API_V1.md`
- Contract chi tiết: `API_CONTRACT.md`
- Error: `API_ERRORS.md`
- Validation: `API_VALIDATION.md`
- Debt rules: `DEBT_ENGINE_RULES.md`
- Migration: `MIGRATION_NOTES.md`

## Runtime boundary

```text
Controller → ApplicationFacade → Services/DebtEngine → Repository → PostgreSQL
                                      ↑
                              AgentToolBoundary
```

Agent không truy cập trực tiếp DbContext/repository. Các endpoint đều lấy ownership từ JWT.

## Cấu hình

Secret local nằm trong `appsettings.Local.json` và không được commit. `appsettings.json` chỉ chứa cấu hình không nhạy cảm/placeholder.

Các cấu hình chính:

- `ConnectionStrings:DefaultConnection`
- `Jwt:*`
- `Gemini:ApiKey`
- `DebtEngine:*`

## Trạng thái

Backend đã có structured scan, confirmation/reject, DebtResult persistence, API v1 aliases, Daily Ledger và Agent boundary. Chưa có Agent runtime production; migration snapshot/test/runtime verification phải được người phụ trách môi trường hoàn tất.
