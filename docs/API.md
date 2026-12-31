# API và contract

Tài liệu hợp đồng backend hiện hành: endpoint, trạng thái scan, lỗi, validation, quy tắc Debt Engine và biên gọi cho Agent.

> Đã đối chiếu với code ngày **29/12/2026**, cập nhật **31/12/2026** sau khi build + test chạy xanh. Các endpoint Phase 4–5 (register, đổi mật khẩu, Agent, health, rate limit) đã được bổ sung.

## Nguyên tắc chung

- Mọi endpoint ngoài `login` đều yêu cầu JWT.
- `userId` lấy từ claim phía server, **không bao giờ nhận từ client**.
- Mọi truy vấn đều lọc theo chủ sở hữu và bỏ qua bản ghi đã soft-delete.

## Endpoint

### Authentication

```text
POST /api/login
POST /api/v1/login
GET  /api/profile
GET  /api/v1/profile
POST /api/v1/register
POST /api/v1/change-password
```

`login` trả JWT; password không nằm trong response. Alias `/api/v1/login` và `/api/v1/profile` đã bật. `register` tạo tài khoản (email unique); `change-password` đổi mật khẩu của chính người dùng. Login có rate limit theo IP (10 lần / 5 phút).

Tạo tài khoản bằng CLI khi vận hành: `dotnet run -- --create-user --email <e> --password <p> [--name <n>] [--role <r>]`.

### API v1

```text
POST  /api/v1/scan-image/upload
POST  /api/v1/scan-image/{scanImageId}/nutrition-confirmation
GET   /api/v1/invoke/get-invoke?scanImageId={id}
GET   /api/v1/invoke?page=1&pageSize=10&startDate=YYYY-MM-DD&endDate=YYYY-MM-DD
GET   /api/v1/ledger/daily?date=YYYY-MM-DD
GET   /api/v1/debt-engine/rule
POST  /api/v1/exercise/create
PATCH /api/v1/exercise/{exerciseId}/completion
POST  /api/v1/agent/chat
```

Route `/api/...` cũ được giữ tạm cho tương thích ngược. Thời hạn bỏ các route này là việc trong plan.

Upload/scan có rate limit theo `userId` (trần mỗi ngày). `agent/chat` dùng chung policy rate limit với upload.

### Vận hành

```text
GET /health
```

`/health` kiểm tra kết nối database và cấu hình provider, trả JSON chỉ gồm tên + trạng thái từng mục (không lộ chi tiết). Dùng cho readiness probe.

## Scan

### Upload

- File bắt buộc.
- Tối đa 10 MB.
- Chấp nhận JPEG, PNG, WEBP.

### Trạng thái

```text
processing
extracted
needs_confirmation
completed
failed
rejected
```

`extracted` được gán sau khi lưu metadata AI; Angular cũng khai báo trạng thái này. Chỉ scan ở `needs_confirmation` mới được confirm hoặc reject; gọi lại trả lỗi contract chuẩn.

### Kết quả

`HealthInvoiceDto` và `HealthInvoiceDetailDto` trả `processing` metadata gồm status, missing fields, assumptions và confidence status, cùng `nutrition`, `visuals`, `exercises` và `debt`. `debt.ruleVersion` được lưu theo từng scan trong bảng `DebtResults`.

## Nutrition confirmation

```text
POST /api/v1/scan-image/{scanImageId}/nutrition-confirmation
```

```json
{
  "decision": "confirm",
  "nutrition": {
    "energyKcal": 450,
    "carbohydrateG": 55,
    "sugarG": 18,
    "proteinG": 20,
    "fatG": 14,
    "saturatedFatG": 4,
    "fiberG": 6,
    "sodiumMg": 500,
    "cholesterolMg": 40
  }
}
```

Từ chối:

```json
{ "decision": "reject" }
```

Quy tắc:

- `decision` bắt buộc, chỉ nhận `confirm` hoặc `reject`.
- `nutrition` bắt buộc khi `decision = confirm`.
- Giá trị dinh dưỡng không được âm.
- Chỉ chủ sở hữu của scan đang ở `needs_confirmation` mới được confirm hoặc reject.

Confirm sẽ ghi `user_confirmed`, chạy lại visual, exercise và Debt Engine trong một transaction, rồi chuyển scan sang `completed`.

## History và Ledger

```text
GET /api/v1/invoke?page=1&pageSize=10&startDate=YYYY-MM-DD&endDate=YYYY-MM-DD
GET /api/v1/ledger/daily?date=YYYY-MM-DD
```

- History trả `items`, `page`, `pageSize`, `totalItems`, `totalPages`. Client Angular đã bỏ các alias cũ `listInvoke`/`total` (type `PagedScanHistory` chỉ còn các field chuẩn trên).
- Page mặc định 1, page size mặc định 10, tối đa 100.
- Ledger trả tổng calo, tổng đường, tổng cục đường, tổng phút tập, tổng health score, rule version và danh sách item trong ngày.
- MVP dùng múi giờ cố định `Asia/Ho_Chi_Minh`; `date` không truyền sẽ lấy ngày hiện tại theo múi giờ Việt Nam, không theo múi giờ máy chủ.
- Các trường thời gian trả về (`createdAt`, `date`) có offset `+07:00`; client không được tự coi timestamp là UTC hoặc dùng múi giờ thiết bị để đổi ngày.

## Debt Engine

Rule được bind từ section `DebtEngine` trong cấu hình:

| Khóa | Ý nghĩa |
|---|---|
| `RuleVersion` | Phiên bản công thức, lưu kèm mỗi kết quả |
| `SugarGramsPerCube` | Số gram đường quy ra một cục đường |
| `SugarGramsPerWorkoutMinute` | Số gram đường quy ra một phút tập |
| `SugarCubeScoreWeight` | Trọng số cục đường trong điểm |
| `CaloriesScoreDivisor` | Số chia calo trong điểm |
| `MaxHealthDamageScore` | Trần điểm |
| `MediumScoreThreshold` | Ngưỡng mức trung bình |
| `HighScoreThreshold` | Ngưỡng mức cao |

Kết quả lưu trong `DebtResults` theo `OutputNutritionId`. Lịch sử đã có DebtResult thì **không tính lại** theo rule mới.

Ranh giới:

- Là heuristic sản phẩm, không phải điểm y khoa.
- Model AI không tự tính Debt Engine.
- Agent chỉ đọc rule, không sửa rule.
- Mọi thay đổi công thức phải đổi `RuleVersion` và ghi lại ảnh hưởng.

```text
GET /api/v1/debt-engine/rule
```

## Hợp đồng lỗi

Mọi response lỗi dùng cùng một dạng `ApiErrorResponse`:

```json
{
  "code": "not_found",
  "message": "Health invoice was not found.",
  "traceId": "00-...",
  "details": null
}
```

Lỗi nghiệp vụ 422 dùng `DomainException`; lỗi provider dùng 502 với mã provider-safe; lỗi hệ thống bất ngờ trả `internal_error` và chỉ ghi chi tiết trong log server.

### Dạng chuẩn — `ApiErrorResponse`

Do `ApiBehaviorConfiguration`, `ApiAuthenticationEvents` và `ApiExceptionMiddleware` sinh ra:

```json
{
  "code": "not_found",
  "message": "Scan image was not found for the current user.",
  "traceId": "00-...",
  "details": null
}
```

| Code | HTTP | Sinh ra khi |
|---|---:|---|
| `validation_failed` | 400 | ModelState không hợp lệ; có `details` theo từng trường |
| `invalid_argument` | 400 | Middleware bắt `ArgumentException` |
| `not_found` | 404 | Middleware bắt `KeyNotFoundException` |
| `unauthorized` | 401 | Token thiếu, hết hạn hoặc claim không hợp lệ |
| `forbidden` | 403 | Token hợp lệ nhưng không đủ quyền |
| `domain_rule_failed` hoặc mã nghiệp vụ cụ thể | 422 | `DomainException` |
| `request_canceled` | 499 | Request bị hủy |
| `provider_not_configured` / `provider_unavailable` / `provider_request_failed` / `provider_invalid_response` | 502 | Lỗi nhà cung cấp AI; message cố định, không lộ tên provider, URL hay nội dung exception |
| `internal_error` | 500 | Exception không dự kiến; chi tiết chỉ ở log server |


Ví dụ lỗi validation:

```json
{
  "code": "validation_failed",
  "message": "Request validation failed.",
  "traceId": "00-...",
  "details": {
    "Decision": ["Decision must be either 'confirm' or 'reject'."]
  }
}
```

### Quy tắc bảo mật lỗi

- Không response nào chứa stack trace, chi tiết EF/database, API key, password hoặc raw provider response.
- `FailureReason` của scan chỉ chứa thông báo nhóm an toàn cho người dùng; chi tiết nội bộ chỉ nằm trong log server.
- `traceId` dùng để tra log phía server.
- Lỗi do framework sinh ra (400 model state, 401 challenge, 403 forbidden) cũng dùng đúng dạng `ApiErrorResponse` này.

TASK-18 đã chuẩn hóa các lỗi controller và middleware theo các quy tắc trên.

Nguyên tắc cần giữ: **không lộ** stack trace, chi tiết database, API key hay response thô của provider ra client. `traceId` dành cho điều tra phía server.

Toàn bộ mục này nằm trong TASK-18 của `PROJECT_TASK_PLAN.md`.

## Agent boundary

`ApplicationFacade` là lớp use-case chung cho controller, client và integration sau này. `AgentToolBoundary` là biên dành riêng cho Agent.

Agent **không** truy cập repository, EF DbContext hay Gemini service.

```text
ScanFoodAsync
ConfirmNutritionAsync
GetHealthInvoiceAsync
GetDailyLedgerAsync
GetScanHistoryAsync
GetDebtEngineRule
```

Agent MVP (Phase 5) **đã triển khai**: biên `IAgentToolBoundary` thu hẹp còn **ba tool chỉ đọc** — `GetDailyLedgerAsync`, `GetScanHistoryAsync`, `GetDebtEngineRule` — và `userId` lấy từ claim phía server, không nằm trong chữ ký tool nên Agent không thể truyền định danh người dùng. Xem TASK-08, TASK-10, TASK-12.

## Agent chat

```text
POST /api/v1/agent/chat
```

Yêu cầu JWT. Agent chạy vòng gọi tool qua Gemini function-calling, chỉ dùng ba tool đọc ở trên.

```json
{ "message": "Hôm nay tôi nợ bao nhiêu cục đường?" }
```

Phản hồi gồm câu trả lời của Agent (văn bản). Guardrail trong `AgentSystemPrompt`: không tư vấn y khoa, không truy cập dữ liệu người khác, không bịa khi thiếu dữ liệu, không sửa rule. Cần **Gemini API key thật** trong `appsettings.Local.json` mới hoạt động; thiếu key sẽ trả lỗi provider theo hợp đồng lỗi chuẩn. Agent MVP **chỉ đọc**, chưa có tool ghi (Phase 6).
