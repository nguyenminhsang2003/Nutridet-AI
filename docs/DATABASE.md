# Database

PostgreSQL qua EF Core/Npgsql. Khóa chính là `int`, không phải UUID như bản phác thảo đầu tiên.

> Đã đối chiếu với code ngày **29/12/2026**, cập nhật migration ngày **31/12/2026** sau khi chạy EF thật.

## Entity

### User

```text
UserId       int PK
Email        varchar(255)
Password     varchar(255)   # lưu hash
Name         varchar(150)
Role         varchar(20)
CreatedAt    timestamp
```

### ScanImage

```text
ScanImageId          int PK
UserId               int FK -> User
ImageUrl             varchar(500) nullable
AiProvider           varchar(50) nullable
AiModel              varchar(100) nullable
PromptVersion        varchar(50) nullable
RawTextResponse      text nullable
ParsedNutritionJson  text nullable
AssumptionsJson      text nullable
MissingFieldsJson    text nullable
AiConfidence         numeric(10,2) nullable
ConfidenceStatus     varchar(20) nullable
Status               varchar(30)
FailureReason        varchar(500) nullable
CreatedAt            timestamp
CompletedAt          timestamp nullable
IsDelete             boolean        # true = soft-deleted
```

`OutputNutrition` là navigation optional: scan tồn tại được trước khi nutrition được xác nhận và lưu.

### OutputNutrition

```text
OutputNutritionId  int PK
ScanImageId        int unique FK -> ScanImage
EnergyKcal         numeric(10,2) nullable
CarbohydrateG      numeric(10,2) nullable
SugarG             numeric(10,2) nullable
ProteinG           numeric(10,2) nullable
FatG               numeric(10,2) nullable
SaturatedFatG      numeric(10,2) nullable
FiberG             numeric(10,2) nullable
SodiumMg           numeric(10,2) nullable
CholesterolMg      numeric(10,2) nullable
CreatedAt          timestamp
```

### DebtResult

```text
DebtResultId       int PK
OutputNutritionId  int unique FK -> OutputNutrition
RuleVersion        varchar(50)
SugarCubes         numeric(10,2)
WorkoutMinutes     numeric(10,2)
HealthDamageScore  numeric(10,2)
FeedbackLevel      varchar(20)
CreatedAt          timestamp
```

Lưu lại để lịch sử không bị tính lại theo rule mới. Có index trên `RuleVersion`.

### OutputNutritionVisual

```text
Id                 int PK
OutputNutritionId  int FK
Nutrient           varchar(50)
OriginalValue      numeric(10,2) nullable
VisualName         varchar(100)
VisualValue        numeric(10,2) nullable
```

### OutputNutritionExcercise

Tên class và table giữ spelling cũ `Excercise` để không phá migration và client cũ. API chuẩn mới dùng `exercise`.

```text
Id                 int PK
OutputNutritionId  int FK
Nutrient           varchar(50)
OriginalValue      numeric(10,2) nullable
Excercise          varchar(100)
ExcerciseValue     numeric(10,2) nullable
Unit               varchar(50)
IsDone             boolean
```

### Bảng rule

- `NutritionVisualRules`: quy đổi nutrient sang hình ảnh trực quan (`Nutrient`, `ReferenceAmount`, `VisualName`).
- `NutritionExcerciseRules`: quy đổi nutrient sang bài tập (`Nutrient`, `ReferenceAmount`, `Excercise`, `Unit`).

`Nutrient` phải khớp **đúng tên property** của `OutputNutritionDto` (`energyKcal`, `sugarG`, ...), vì service dùng danh sách field tường minh để quy đổi.

Hai bảng rule được **seed sẵn trong `OnModelCreating` bằng `HasData`** (9 rule visual + 2 rule exercise, `CreatedAt` cố định `2026-12-29`). Database tạo mới qua migration sẽ tự có dữ liệu này, không cần migration seed riêng.

## Migration

> **Cập nhật 31/12/2026:** lịch sử migration cũ đã được **gộp về một migration gốc duy nhất**. Trước đó hai migration `AddDebtResults` và `AddScanProcessingMetadata` thiếu `.Designer.cs` nên EF bỏ qua, không bao giờ áp; cộng với snapshot lệch model nên `database update` bị lỗi `PendingModelChangesWarning` rồi `column "ConfidenceStatus" already exists`. Vì DB còn trống (lần đầu chạy), đã xóa toàn bộ migration cũ và sinh lại một `InitialCreate`.

### 20261231041254_InitialCreate (hiện hành)

Migration gốc duy nhất, dựng toàn bộ schema từ model hiện tại trong một lần:

- Tất cả bảng: `Users`, `ScanImages` (đủ cột metadata AI: `Status`, `AiModel`, `PromptVersion`, `ParsedNutritionJson`, `AssumptionsJson`, `MissingFieldsJson`, `ConfidenceStatus(20)`, `FailureReason`, `CompletedAt`), `OutputNutritions`, `DebtResults`, `OutputNutritionVisuals`, `OutputNutritionExcercises`, `NutritionVisualRules`, `NutritionExcerciseRules`.
- Index: unique `Users.Email` (filter `Email IS NOT NULL`), `ScanImages(UserId, CreatedAt)`, unique `OutputNutritions.ScanImageId`, unique `DebtResults.OutputNutritionId`, `DebtResults.RuleVersion`, index các bảng con.
- Check-constraint: `CK_NutritionVisualRules_ReferenceAmount_Positive`, `CK_NutritionExcerciseRules_ReferenceAmount_Positive`.
- Seed dữ liệu rule bằng `HasData` (9 visual + 2 exercise).

Đã áp thành công vào database `nutridet` (`127.0.0.1:54321`) ngày 31/12/2026.

### Lưu ý chung

- Snapshot EF (`NutridetAiDbContextModelSnapshot.cs`) giờ khớp với `InitialCreate`; từ nay mỗi thay đổi model phải sinh migration mới bằng `dotnet ef migrations add <Tên>`, không sửa snapshot bằng tay.
- Các migration lịch sử cũ (Feb–Mar 2026 và các migration Dec bị lỗi) không còn trong source nhưng vẫn truy được qua git nếu cần.
- Khi lên production với DB đã có dữ liệu: **không** dùng lại cách gộp này; phải viết migration incremental và backup + chạy thử staging trước.

## Hiện trạng schema

Những điểm dưới đây là hiện trạng thật của schema sau khi chạy `InitialCreate`, mỗi mục ứng với một task trong `PROJECT_TASK_PLAN.md`.

| Hiện trạng | Task |
|---|---|
| `ImageUrl` lưu URL tương đối tới file trong `wwwroot/scan-images`; base64 không lưu trong DB | TASK-14 |
| Hai bảng rule được seed bằng `HasData` trong DbContext; DB tạo mới tự có dữ liệu | TASK-17 |
| Unique index cho `Users.Email` (filter NOT NULL) đã có; DB có dữ liệu duplicate email cũ cần dọn trước khi migrate | TASK-20, TASK-01 |
| `ScanImages(UserId, CreatedAt)` đã có index phục vụ history và ledger | TASK-01 |
| MVP dùng `Asia/Ho_Chi_Minh` qua `IClock`; cột timestamp là `timestamp without time zone` | TASK-16 |
| `ReferenceAmount` được chặn lớn hơn 0 bằng check constraint và service guard | TASK-17 |

