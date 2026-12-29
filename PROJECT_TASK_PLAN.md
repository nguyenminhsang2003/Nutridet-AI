# NutriDet-AI — Giai đoạn 2: File công việc còn lại và phân task

> Giai đoạn 1 đã kết thúc dang dở. Đây là file công việc duy nhất của Giai đoạn 2. Không chạy build/test/migration trong phiên chỉnh sửa hiện tại; người phụ trách môi trường sẽ xác minh sau khi merge.

## Trạng thái đã hoàn thành

- Bảo mật cơ bản và ownership theo JWT.
- Structured AI scan và scan status.
- Nutrition confirmation/reject.
- Health Invoice.
- Debt Engine + RuleVersion.
- DebtResult persistence source + migration source.
- Daily Ledger.
- API v1 aliases.
- ApplicationFacade.
- AgentToolBoundary.
- Angular typed client cơ bản.
- Error contract và validation filter source.
- Tài liệu product/API/architecture hiện hành.

## P0 — phải hoàn tất trước Agent runtime

### TASK-01 — EF migration/snapshot và dữ liệu cũ

- Owner: __________
- Đối chiếu model với migration/snapshot.
- Regenerate snapshot/designer bằng EF tooling ở môi trường được phép.
- Chốt `ScanImage.OutputNutrition` optional.
- Review/backfill status cũ theo OutputNutrition.
- Quyết định backfill DebtResult lịch sử.
- Acceptance: migration idempotent, snapshot đúng, dữ liệu cũ truy nguyên được.

### TASK-02 — Scan state machine và confirmation idempotency

- Owner: __________
- Chốt transition processing/extracted/needs_confirmation/completed/failed/rejected.
- Không confirm lần hai hoặc tạo duplicate output.
- Retry failed scan riêng.
- Audit user correction.
- Acceptance: mọi transition lỗi trả code chuẩn.

### TASK-03 — Gemini/provider hardening

- Owner: __________
- Timeout/cancellation/rate-limit/provider error.
- Null-safe parse candidates/parts/text.
- Validate API key/config khi startup.
- Không log raw image/key/password.
- Confidence phải có định nghĩa; không giả danh confidence số.

### TASK-04 — Viết bộ test

- Owner: __________
- Unit: Debt Engine, parser, state, validation, rule version.
- Integration: login, ownership, scan, confirmation, reject, ledger, pagination.
- Regression: API v1/legacy alias/HealthInvoice.
- Chỉ viết test ở task code; người có môi trường chạy sau.

## P1 — hoàn thiện API/client/vận hành

### TASK-05 — API v1 chính thức và deprecation

- Owner: __________
- Quyết định thêm `/api/v1/login`.
- Chuẩn hóa toàn bộ naming Exercise/HealthInvoice.
- Ghi thời hạn route legacy.
- Đồng bộ Swagger/API docs.

### TASK-06 — Angular cleanup

- Owner: __________
- Xóa `any` còn lại.
- Route guard/logout.
- Error/traceId UI.
- Tách component scan confirmation/invoice khi cần.
- Weekly/monthly ledger nếu MVP yêu cầu.

### TASK-07 — Production hardening

- Owner: __________
- Named HttpClient + timeout/cancellation.
- Retry giới hạn.
- Rate limit login/upload.
- Structured logging/audit log.
- Object storage ảnh, không lưu base64 lâu dài.
- Health check DB/provider.

## P2 — Agent

### TASK-08 — Agent runtime MVP

- Owner: __________
- Gọi `IAgentToolBoundary`.
- Tools: scan, confirm, invoice, ledger, history, rule read.
- Instructions rõ; hỏi lại khi thiếu dữ liệu.
- Không truy cập EF/repository/user khác.

### TASK-09 — Agent guardrails/evals

- Owner: __________
- Input relevance/safety/PII.
- Tool authorization.
- Medical boundary.
- Human handoff.
- Eval cases: missing fields, failed provider, retry, user khác, rule change.

## Definition of Done trước Agent

- [ ] Migration/snapshot đã được regenerate và verify.
- [ ] Scan state machine/idempotency rõ.
- [ ] Provider timeout/error/null handling hoàn chỉnh.
- [ ] Confirmation/reject có audit.
- [ ] DebtResult + RuleVersion truy nguyên được.
- [ ] API v1 là contract chính.
- [ ] Angular typed client không còn API call rải rác.
- [ ] Error response thống nhất.
- [ ] Test đã được viết và người phụ trách môi trường đã chạy xác minh.
- [ ] Production hardening cơ bản hoàn tất.
- [ ] Agent boundary + guardrails/evals sẵn sàng.

> Flutter/mobile **ngoài phạm vi Giai đoạn 2**, không có task trong file này. Chỉ xem xét ở một giai đoạn tương lai sau khi backend/Agent ổn định.

## Dependency

```text
TASK-01 → TASK-02 → TASK-05 → TASK-06
TASK-03 → TASK-02
TASK-01 + TASK-02 → TASK-04
TASK-04 + TASK-05 → TASK-07
TASK-02 + TASK-05 + TASK-04 → TASK-08
TASK-08 → TASK-09
```
