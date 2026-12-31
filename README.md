# NutriDebt AI

Ứng dụng sức khỏe biến dữ liệu dinh dưỡng thành đơn vị dễ cảm nhận: số **cục đường**, số **phút tập để trả nợ**, và một **Health Damage Score**. Mục tiêu là cho người dùng thấy "cái giá" của một lựa chọn ăn uống, thay vì chỉ đọc con số calo.

Người dùng chụp nhãn dinh dưỡng, backend gọi AI đọc số, kiểm tra dữ liệu, rồi tự tính các chỉ số ở phía server. Định vị sản phẩm là **Health Reality Mirror**: phản chiếu hậu quả ước tính của một lựa chọn, để người dùng tự điều chỉnh hành vi.

Health Damage Score là heuristic sản phẩm, **không phải chẩn đoán y khoa**.

## Tài liệu

| File | Nội dung |
|---|---|
| `PROJECT_TASK_PLAN.md` | Công việc còn lại. Nguồn duy nhất về task. |
| `docs/API.md` | Endpoint, scan status, lỗi, validation, Debt Engine rules, Agent boundary |
| `docs/DATABASE.md` | Entity, attribute, migration, hiện trạng schema |
| `document/ideal/` | Ý tưởng giai đoạn 1 và giai đoạn 2 |
| `document/giai đoạn 1(5_2_2026-27_3_2026)/` | Mục tiêu và kết quả đạt được |
| `document/giai đoạn 2(28_12_2026-now)/` | Mục tiêu và kết quả đạt được |

## Trạng thái

Giai đoạn 1 (5/2/2026 – 27/3/2026) kết thúc dang dở. Giai đoạn 2 (từ 28/12/2026) tiếp tục trên code cũ, không làm lại từ đầu: dọn nền tảng, chuẩn hóa API và chuẩn bị Agent.

| Thành phần | Trạng thái |
|---|---|
| Backend | ASP.NET Core .NET 8, PostgreSQL, EF Core/Npgsql. Đang chạy. |
| Web | Angular 21. Client chính hiện nay. |
| Mobile | Chưa có source. Chỉ xem xét sau khi backend và Agent ổn định. |
| AI | Gemini multimodal, trích xuất có cấu trúc, lưu kèm provider/model/prompt version. |
| Debt Engine | Ở backend, có RuleVersion, kết quả lưu theo từng scan. |
| Agent | Đã có `IAgentToolBoundary`. Chưa có runtime. |

### Đã có

AI scan ảnh, Health Invoice, visual nutrition, quy đổi bài tập, Debt Engine có RuleVersion, DebtResult lưu theo từng nutrition output, scan status đầy đủ, nutrition confirmation/reject, scan history có phân trang, Daily Ledger, Angular typed client, API v1 aliases, ApplicationFacade và AgentToolBoundary.

### Chưa có

Agent runtime thật, ledger tuần/tháng, smart suggestions, source mobile, gamification, storage và observability production. Chi tiết và thứ tự ưu tiên nằm trong `PROJECT_TASK_PLAN.md`.

## Kiến trúc

```text
Angular Web (JWT + multipart image)
        ↓ API v1
Controller            HTTP, auth claim, status code
        ↓
ApplicationFacade     điều phối use case
        ↓
Services              scan, confirmation, ledger, Debt Engine, AI provider
        ↓
Repositories          truy cập dữ liệu và lọc theo chủ sở hữu
        ↓
PostgreSQL
```

Agent tương lai đi qua một nhánh riêng, không chạm EF:

```text
Agent runtime → IAgentToolBoundary → IApplicationFacade → Services → Repositories
```

## Luồng quét

```text
Ảnh
→ Gemini structured extraction
→ validate, ghi assumptions và missing fields
→ thiếu trường cốt lõi  → needs_confirmation → người dùng confirm hoặc reject
→ đủ dữ liệu            → Debt Engine + Visual + Exercise
→ lưu OutputNutrition, DebtResult, RuleVersion
→ completed
```

Lỗi provider hoặc lỗi workflow chuyển scan sang `failed` kèm failure reason.

## Cấu trúc thư mục

```text
Nutridet-AI/
├── README.md
├── PROJECT_TASK_PLAN.md
├── docs/                     tài liệu kỹ thuật: API, database
├── document/                 ý tưởng, mục tiêu và kết quả từng giai đoạn
│   ├── ideal/
│   ├── giai đoạn 1(5_2_2026-27_3_2026)/
│   └── giai đoạn 2(28_12_2026-now)/
├── nutridet-ai-api/          ASP.NET Core backend
│   └── nutridet-ai-api/
│       ├── Application/      use-case facade + Agent boundary
│       ├── Configuration/    Debt Engine và provider options
│       ├── Controllers/      HTTP endpoint + API v1 aliases
│       ├── DTO/              request/response contract
│       ├── Infrastructure/   error middleware và validation filter
│       ├── Migrations/       EF migration source
│       ├── Models/           entity PostgreSQL
│       ├── Repositories/     data access và ownership query
│       └── Services/         scan, ledger, Debt Engine, provider
├── nutridet-ai-web/          Angular client
└── nutridet-ai-mobile/       chỗ dành cho Flutter sau này, chưa có source
```

## Cách chạy

### Backend

Tạo `nutridet-ai-api/nutridet-ai-api/appsettings.Local.json` (file này đã nằm trong `.gitignore`, không commit):

```json
{
  "ConnectionStrings": { "DefaultConnection": "Host=...;Database=...;Username=...;Password=..." },
  "Jwt": { "Key": "chuỗi bí mật, tối thiểu 32 byte" },
  "Gemini": { "ApiKey": "..." }
}
```

`appsettings.json` chỉ chứa cấu hình không nhạy cảm, `DebtEngine:*`, `Storage:*` và `TimeZone:Id = Asia/Ho_Chi_Minh`. MVP dùng múi giờ cố định Việt Nam để cắt ngày ledger.

```bash
cd nutridet-ai-api/nutridet-ai-api
dotnet ef database update

# Chạy một lần nếu database còn password plaintext từ bản cũ.
dotnet run -- --migrate-legacy-passwords

dotnet run --launch-profile https
``` 

Sau khi migrate, login chỉ chấp nhận password hash do `PasswordHasher` tạo. Không dùng chuỗi hash trong database làm password.

Backend chạy ở `https://localhost:7090` và `http://localhost:5189`. Swagger mở ở `/swagger`, chỉ bật trong môi trường Development.

### Lưu ảnh scan

Ảnh upload được lưu tại `nutridet-ai-api/nutridet-ai-api/wwwroot/scan-images` và được phục vụ qua `/scan-images/{fileName}`. Database chỉ lưu URL tương đối, không lưu base64. Thư mục runtime này đã được thêm vào `.gitignore`.

### Web

```bash
cd nutridet-ai-web
npm install
npm start
```

CORS phía backend hiện chỉ cho phép `http://localhost:53935`, nên dev server phải chạy đúng cổng đó, hoặc sửa policy trong `Program.cs`.

### Trước khi chạy lần đầu trên database mới

Migration `20261229000000_SeedNutritionRules` đã seed các rule cho `NutritionVisualRules` và `NutritionExcerciseRules`. Chạy `dotnet ef database update` để áp dụng migration. `ReferenceAmount` được database chặn phải lớn hơn 0.

## Nguyên tắc phát triển

### Sản phẩm

- Cảm xúc hỗ trợ hiểu dữ liệu, nhưng không được biến heuristic thành chẩn đoán.
- Giá trị ước tính phải ghi rõ assumptions, confidence và missing fields.
- Người dùng có quyền sửa hoặc từ chối kết quả AI.
- Feedback khuyến khích thay đổi nhỏ, không phán xét.

### Backend

- Ổn định backend và dữ liệu trước khi thêm Agent.
- LLM chỉ trích xuất và điều phối; business logic nằm ở backend.
- Mọi dữ liệu giới hạn theo user lấy từ JWT phía server, không nhận userId từ client.
- Mọi thay đổi công thức Debt Engine phải đổi `RuleVersion`.
- Agent không truy cập trực tiếp EF, repository hay Gemini service.
- `Controllers/` chỉ xử lý HTTP; `Application/` điều phối use case; `Services/` chứa nghiệp vụ; `Repositories/` chỉ truy cập dữ liệu.

### Frontend

- Không gọi URL API trực tiếp trong component; dùng `NutriDetApiService`.
- Không dùng `any` cho contract mới.
- Không tự tính Debt Engine ở frontend; chỉ hiển thị `ruleVersion` và kết quả backend.

### Quy trình

- Không chạy build, test hay migration trong phiên chỉnh sửa nếu chưa được yêu cầu. Người phụ trách môi trường chạy bước xác minh sau khi merge.
