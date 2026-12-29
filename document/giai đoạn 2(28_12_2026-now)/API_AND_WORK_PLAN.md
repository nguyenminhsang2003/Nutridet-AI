# Giai đoạn 2 — API và công việc còn lại

## API v1 chính

Tất cả endpoint yêu cầu JWT; `userId` lấy từ claim server.

```text
POST  /api/v1/scan-image/upload
POST  /api/v1/scan-image/{scanImageId}/nutrition-confirmation
GET   /api/v1/invoke/get-invoke?scanImageId={id}
GET   /api/v1/invoke?page=1&pageSize=10
GET   /api/v1/ledger/daily?date=YYYY-MM-DD
GET   /api/v1/debt-engine/rule
POST  /api/v1/exercise/create
PATCH /api/v1/exercise/{exerciseId}/completion
```

Route `/api/...` cũ giữ tạm cho compatibility.

### Scan

- Ảnh tối đa 10 MB.
- JPEG/PNG/WEBP.
- Kết quả có `processing`, `nutrition`, `visuals`, `exercises`, `debt`.
- Status: `processing`, `extracted`, `needs_confirmation`, `completed`, `failed`, `rejected`.

### Confirmation

`confirm` bắt buộc có nutrition; `reject` không cần nutrition. Chỉ scan `needs_confirmation` của user hiện tại mới được xử lý.

### Error

```text
400 validation_failed / invalid_argument
401 unauthorized
404 not_found
422 invalid_operation
500 internal_error
```

Response lỗi có `code`, `message`, `traceId`, `details`.

## Application/Agent boundary

Controller gọi `ApplicationFacade`. Agent gọi `IAgentToolBoundary`, không truy cập EF/repository.

```text
ScanFoodAsync
ConfirmNutritionAsync
GetHealthInvoiceAsync
GetDailyLedgerAsync
GetScanHistoryAsync
GetDebtEngineRule
```

## Database/migration

- Regenerate EF snapshot/designer bằng tooling.
- Chốt `ScanImage.OutputNutrition` optional trong lifecycle processing.
- Review migration structured scan.
- Review migration DebtResult.
- Backfill scan cũ: có OutputNutrition thì completed; không có thì review/processing.
- Quyết định backfill DebtResult lịch sử.
- Backup DB và chạy staging trước production.

## Công việc còn lại

### P0

- Chốt migration/snapshot.
- Chốt scan state machine và confirmation idempotency.
- Hoàn thiện Gemini timeout/cancellation/rate-limit/null handling.
- Hoàn thiện cấu hình secret/JWT/Gemini/DB.
- Viết unit/integration/regression tests.

### P1

- Chốt deprecation route cũ.
- Dọn naming `Excercise`/`Reponsitory`/`Invoke` theo alias an toàn.
- Dọn Angular: bỏ `any`, route guard, logout, error UI.
- Hoàn thiện weekly/monthly ledger nếu cần.
- Production hardening: logging, audit, rate limit, object storage, health check.

### P2

- Agent runtime MVP qua `IAgentToolBoundary`.
- Agent instructions, guardrails, human handoff và evals.

### P3

- Flutter prototype sau khi backend/API/Agent ổn định.

## Definition of Done trước Agent

- Migration/snapshot đồng bộ.
- Scan state machine ổn định.
- Confirmation/reject idempotent.
- DebtResult/RuleVersion truy nguyên được.
- API v1 ổn định.
- Angular dùng typed service.
- Error contract thống nhất.
- Test đã viết và được chạy bởi người phụ trách môi trường.
- Provider/production hardening cơ bản hoàn tất.
