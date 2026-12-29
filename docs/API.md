# API và contract

Tài liệu hợp đồng backend hiện hành: endpoint, trạng thái scan, lỗi, validation, quy tắc Debt Engine và biên gọi cho Agent.

> Đã đối chiếu với code ngày **29/12/2026**. Những chỗ tài liệu và code chưa khớp đều được ghi rõ là *hiện trạng*.

## Nguyên tắc chung

- Mọi endpoint ngoài `login` đều yêu cầu JWT.
- `userId` lấy từ claim phía server, **không bao giờ nhận từ client**.
- Mọi truy vấn đều lọc theo chủ sở hữu và bỏ qua bản ghi đã soft-delete.

## Endpoint

### Authentication

```text
POST /api/login
GET  /api/profile
```

`login` trả JWT; password không nằm trong response. Alias `/api/v1/login` chưa bật, là việc trong `PROJECT_TASK_PLAN.md`.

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
```

Route `/api/...` cũ được giữ tạm cho tương thích ngược. Thời hạn bỏ các route này là việc trong plan.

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

`extracted` hiện có trong hằng số và tài liệu nhưng **chưa bao giờ được gán** trong code, và client Angular cũng không khai báo. Cần chốt dứt điểm (xem TASK-02).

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

- History trả `items`, `page`, `pageSize`, `totalItems`, `totalPages`. Hiện còn trả kèm alias cũ `listInvoke` và `total` trỏ vào cùng dữ liệu, sẽ bỏ theo plan.
- Page mặc định 1, page size mặc định 10, tối đa 100.
- Ledger trả tổng calo, tổng đường, tổng cục đường, tổng phút tập, tổng health score, rule version và danh sách item trong ngày.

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

Hiện có **hai dạng response lỗi khác nhau**, tuỳ lỗi phát sinh ở đâu.

### Dạng 1 — `ApiErrorResponse`

Do `ApiValidationFilter` và `ApiExceptionMiddleware` sinh ra:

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
| `validation_failed` | 400 | `ApiValidationFilter` bắt được ModelState không hợp lệ; có `details` theo từng trường |
| `invalid_argument` | 400 | Middleware bắt `ArgumentException` |
| `not_found` | 404 | Middleware bắt `KeyNotFoundException` |
| `invalid_operation` | 422 | Middleware bắt `InvalidOperationException` |
| `internal_error` | 500 | Middleware bắt mọi exception còn lại |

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

### Dạng 2 — `{ "message": "..." }`

Khi controller tự trả lỗi thì response **không có `code` và `traceId`**:

```json
{ "message": "userId is invalid" }
```

Áp dụng cho: toàn bộ 401 của các controller, 400 khi tham số đầu vào sai, 404 khi không tìm thấy, và 422 trong `ScanImageController`.

Riêng `AuthController` trả 401 là **một chuỗi thuần**, không phải JSON object:

```text
"Username hoặc Password sai"
```

### Hiện trạng cần xử lý

- Hai dạng response trên cần gộp về một. Client đang phải đoán xem đọc `message` ở đâu.
- Mã `unauthorized` có trong tài liệu cũ nhưng **không có đường code nào sinh ra nó**.
- `InvalidOperationException` bị map thành 422 kèm thông báo nội bộ, trong khi loại exception này được .NET và EF ném ra ở nhiều chỗ không liên quan nghiệp vụ.
- `FailureReason` được gán từ `ex.Message` rồi trả ra client trong `HealthInvoiceDetailDto` và `ScanHistoryItemDto`, có thể lộ chi tiết provider hoặc database.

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

Theo plan, Agent MVP sẽ thu hẹp còn ba tool chỉ đọc (`GetDailyLedgerAsync`, `GetScanHistoryAsync`, `GetDebtEngineRule`), và `userId` sẽ bị bỏ khỏi chữ ký để Agent không có cách nào truyền định danh người dùng. Xem TASK-08, TASK-10 và TASK-12.
