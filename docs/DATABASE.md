# Database

PostgreSQL qua EF Core/Npgsql. Khóa chính là `int`, không phải UUID như bản phác thảo đầu tiên.

> Đã đối chiếu với code ngày **29/12/2026**.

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

`Nutrient` phải khớp **đúng tên property** của `OutputNutritionDto` (`energyKcal`, `sugarG`, ...), vì code so khớp bằng reflection.

## Migration

### 20260324010000_AddScanProcessingMetadata

Thêm metadata AI có cấu trúc vào `ScanImages`: `Status`, `AiModel`, `PromptVersion`, `ParsedNutritionJson`, `AssumptionsJson`, `MissingFieldsJson`, `CompletedAt`, `FailureReason` và mở rộng `ConfidenceStatus`.

Các dòng cũ nhận status mặc định `completed` cho tương thích ngược. Cần review và backfill trước khi lên production nếu trạng thái thật không rõ.

### 20260324000000_AddDebtResults

Tạo bảng `DebtResults` quan hệ một-một với `OutputNutrition`. Scan lịch sử **không** được tự sinh DebtResult; ứng dụng chỉ rơi về Debt Engine hiện tại khi bản ghi cũ chưa có kết quả lưu sẵn.

### Lưu ý chung

- EF snapshot trong repo là bản lịch sử, **phải regenerate** bằng EF tooling trước khi apply ở môi trường triển khai.
- Hai migration mới nhất chưa có file `.Designer.cs` đi kèm.
- Không tự backfill mọi scan cũ thành `completed` nếu chúng không có OutputNutrition.
- Backup database và chạy thử ở staging trước production.

## Hiện trạng cần xử lý

Những điểm dưới đây là hiện trạng thật của schema, mỗi mục ứng với một task trong `PROJECT_TASK_PLAN.md`.

| Vấn đề | Task |
|---|---|
| `ImageUrl` là `varchar(500)` nên ảnh base64 bị loại bỏ, không ảnh nào được lưu | TASK-14 |
| Hai bảng rule chưa có seed, database mới cho kết quả rỗng | TASK-17 |
| `Users.Email` chưa có unique index | TASK-20, TASK-01 |
| Chưa có index cho `ScanImages(UserId, CreatedAt)` dù history và ledger lọc theo đó | TASK-01 |
| Toàn bộ cột thời gian là `timestamp without time zone` và code dùng `DateTime.Now`, phụ thuộc múi giờ máy chủ | TASK-16 |
| `ReferenceAmount` trong bảng rule chưa chặn giá trị 0, trong khi code lấy giá trị dinh dưỡng chia cho nó | TASK-17 |
