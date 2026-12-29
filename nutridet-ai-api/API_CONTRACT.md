# NutriDet API Contract

Tài liệu mô tả contract backend hiện hành. Endpoint yêu cầu JWT lấy `userId` từ claim server, không nhận userId từ client.

## Authentication

```text
POST /api/login
```

Trả JWT; password không trả về response. Alias `/api/v1/login` chưa được bật và là task trong `PROJECT_TASK_PLAN.md`.

## API v1

- `POST /api/v1/scan-image/upload`
- `POST /api/v1/scan-image/{scanImageId}/nutrition-confirmation`
- `GET /api/v1/invoke/get-invoke?scanImageId={id}`
- `GET /api/v1/invoke`
- `GET /api/v1/ledger/daily?date=YYYY-MM-DD`
- `GET /api/v1/debt-engine/rule`
- `POST /api/v1/exercise/create`
- `PATCH /api/v1/exercise/{exerciseId}/completion`

Route `/api/...` cũ được giữ tạm thời cho compatibility.

## Structured scan

Scan có thể ở các trạng thái:

```text
processing
extracted
needs_confirmation
completed
failed
rejected
```

`HealthInvoiceDto` trả `processing` metadata: status, missing fields, assumptions, confidence status. `debt.ruleVersion` được lưu theo scan trong `DebtResults`.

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

Reject:

```json
{ "decision": "reject" }
```

Chỉ scan `needs_confirmation` được confirm/reject. Confirm ghi `user_confirmed`, chạy lại visual/exercise/debt trong transaction và chuyển `completed`.

## History/Ledger

```text
GET /api/v1/invoke?page=1&pageSize=10&startDate=YYYY-MM-DD&endDate=YYYY-MM-DD
GET /api/v1/ledger/daily?date=YYYY-MM-DD
```

History trả `items`, `page`, `pageSize`, `totalItems`, `totalPages`. Ledger trả tổng calories, đường, sugar cubes, workout minutes, health score, rule version và items.

## Error

Error contract xem `API_ERRORS.md` và `API_VALIDATION.md`.

## Agent boundary

Agent dùng `IAgentToolBoundary`, không truy cập EF/repository. Tool hiện có:

```text
ScanFoodAsync
ConfirmNutritionAsync
GetHealthInvoiceAsync
GetDailyLedgerAsync
GetScanHistoryAsync
GetDebtEngineRule
```
