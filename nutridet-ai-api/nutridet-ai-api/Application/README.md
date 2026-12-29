# Application boundary

`ApplicationFacade` là lớp use-case chung cho controller, frontend clients và các integration sau này.

`AgentToolBoundary` là biên gọi dành cho Agent. Agent không truy cập trực tiếp repository, EF DbContext hoặc Gemini service.

## Use cases hiện có

- `ScanFoodAsync`
- `GetHealthInvoiceAsync`
- `GetScanHistoryAsync`
- `GetDailyLedgerAsync`

## Nguyên tắc

- `Controllers/` chỉ xử lý HTTP, authentication và status code.
- `Application/` điều phối use case.
- `Services/` chứa nghiệp vụ hiện tại.
- `Repositories/` chỉ truy cập dữ liệu.
- Agent tương lai gọi `IAgentToolBoundary`.
