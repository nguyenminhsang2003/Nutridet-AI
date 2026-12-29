# NutriDet-AI — Giai đoạn 2: File công việc còn lại và phân task

> Giai đoạn 1 đã kết thúc dang dở. Đây là file công việc duy nhất của Giai đoạn 2. Không chạy build/test/migration trong phiên chỉnh sửa hiện tại; người phụ trách môi trường sẽ xác minh sau khi merge.

> Cập nhật 29/12/2026, sau khi rà soát toàn bộ source backend, frontend Angular và tài liệu. Số hiệu task cũ (01–09) giữ nguyên; các phát hiện mới được thêm dưới số 10 trở lên. TASK-08 thu hẹp còn Agent chỉ đọc; TASK-09 trở thành điều kiện chấp nhận của TASK-08 thay vì việc làm sau.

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
- Dọn tài liệu trùng lặp và folder generated (29/12/2026).
- Gộp toàn bộ tài liệu về 5 file: `README.md`, `PROJECT_TASK_PLAN.md`, `docs/API.md`, `docs/DATABASE.md`, `docs/ARCHIVE.md` (29/12/2026).

## P0 — phải hoàn tất trước Agent runtime

Chia nhóm cho dễ theo dõi:

- **Nhóm A — đúng đắn và an toàn:** TASK-00, TASK-17, TASK-18, TASK-14, TASK-16.
- **Nhóm B — nền tảng dữ liệu và provider:** TASK-01, TASK-02, TASK-03.
- **Nhóm C — chuẩn bị Agent và kiểm thử:** TASK-10, TASK-15, TASK-04.

### TASK-00 — Lỗi tính toán và đăng nhập

- Owner: __________
- Khẩu phần: prompt Gemini ưu tiên bảng `per 100g/100ml` nhưng không lấy khối lượng tịnh, nên món ăn hoặc đồ uống cả gói bị tính thiếu nhiều lần. Trích thêm net weight/serving size, hoặc hỏi người dùng phần thực sự đã ăn.
- Ghi rõ cơ sở quy đổi trong output (`per100` / `perServing` / `wholePack`) để Debt Engine, Visual và UI không hiểu nhầm đơn vị.
- `UserService.LoginAsync`: bỏ nhánh so sánh `user.Password == password`. Chuỗi hash trong DB hiện dùng được như mật khẩu, và lần đăng nhập đó ghi đè hash khiến chủ tài khoản mất quyền vào. Migrate hash một lần rồi xóa hẳn nhánh này.
- `ConfirmNutritionAsync`: kiểm lại trường cốt lõi bằng `ScanRequiredFields` trước khi chạy Debt Engine. Thiếu `energyKcal`/`sugarG` phải trả lỗi, không để Debt Engine mặc định thành 0.
- Acceptance: mỗi lỗi có một ca test; đối chiếu tối thiểu 10 ảnh nhãn thật, số liệu khớp với khẩu phần người dùng chọn.

### TASK-17 — Seed bảng rule Visual và Exercise

- Owner: __________
- `NutritionVisualRules` và `NutritionExcerciseRules` là bảng dữ liệu, nhưng **không có seed ở đâu cả**: không `InsertData` trong migration, không `HasData` trong `NutridetAiDbContext`.
- Trong `OutputNutritionVisualService` và `OutputNutritionExcerciseService`, không tìm thấy rule thì `continue`. Trên database mới, **Visual Nutrition và Exercise trả mảng rỗng mà không báo lỗi** — hai tính năng làm nên sản phẩm biến mất lặng lẽ. Máy dev chạy được chỉ vì các dòng rule đã được thêm tay.
- Đưa rule vào migration dạng seed, hoặc kèm file SQL trong repo và ghi vào README cách nạp.
- `Nutrient` trong bảng rule phải khớp đúng tên property của `OutputNutritionDto` (`energyKcal`, `sugarG`, ...) vì code so khớp bằng reflection. Đổi tên property sẽ làm rule mất tác dụng mà không có cảnh báo.
- Chặn `ReferenceAmount = 0`: cả hai service đều chia cho giá trị này mà không kiểm tra.
- Acceptance: tạo database trắng, chạy migration, quét một ảnh và nhận được visual + exercise đầy đủ.

### TASK-18 — Error contract và lộ thông tin nội bộ

- Owner: __________
- `ApiExceptionMiddleware` bắt `InvalidOperationException` rồi trả **422 kèm nguyên văn `ex.Message`**. Loại exception này được .NET/EF ném ra ở rất nhiều chỗ không liên quan nghiệp vụ, nên bug thật sẽ hiện ra như lỗi nghiệp vụ kèm thông báo nội bộ. Tạo một exception riêng cho quy tắc nghiệp vụ (ví dụ `DomainException`) để map sang 422, còn `InvalidOperationException` rơi vào nhánh 500.
- `ScanImageService` lưu `ex.Message` vào `FailureReason`, và trường này được trả ra client trong `HealthInvoiceDetailDto` và `ScanHistoryItemDto`. `API_ERRORS.md` đã ghi là không được lộ chi tiết provider/database ra client — hiện đang vi phạm chính quy tắc đó. Tách thông điệp hiển thị cho người dùng khỏi thông điệp log.
- Sửa các chỗ ném sai loại exception: `OutputNutritionVisualService` ném `NotImplementedException` để chặn tham số sai; `OutputNutritionRepository.SaveOutputNutritionAsync`, `OutputNutritionVisualReponsitory` và `OutputNutritionExcerciseReponsitory` ném `Exception` trần. Tất cả đều thành 500 với thông báo vô nghĩa thay vì 400.
- `DebtEngineService` kiểm tra cấu hình trong constructor và ném `InvalidOperationException`, nên cấu hình sai chỉ lộ ra lúc có request đầu tiên. Chuyển sang kiểm tra lúc khởi động.
- Acceptance: không có response 4xx/5xx nào chứa chi tiết EF, provider hay stack; mỗi mã lỗi trong `API_ERRORS.md` có một ca test.

### TASK-14 — Lưu ảnh quét

- Owner: __________
- Ưu tiên làm sớm. Mỗi ngày chưa sửa là mất thêm dữ liệu thật cần cho TASK-15.
- `ScanImageRepository.CreateProcessingScanAsync` có dòng `imageBase64.Length > 500 ? null : imageBase64`, còn cột `ImageUrl` là `varchar(500)`. Hệ quả: **mọi ảnh thật đều bị bỏ, không báo lỗi**.
- Giao diện đã sẵn sàng hiển thị ảnh: `invoke.component.html` và `invoke-list.component.html` đều bind `imageUrl`, nên người dùng luôn thấy ô trống hoặc dấu gạch.
- Ghi file ra thư mục trên đĩa (object storage sau, xem TASK-07), DB chỉ lưu đường dẫn hoặc khóa.
- Dữ liệu cũ: các scan đang có `ImageUrl = null` cần đánh dấu rõ là không có ảnh, không nhầm với lỗi.
- Giới hạn dung lượng và thời gian giữ ảnh.
- Acceptance: quét một ảnh thật, mở lại lịch sử và hóa đơn vẫn xem được đúng ảnh đó.

### TASK-16 — Chốt múi giờ

- Owner: __________
- Toàn bộ code dùng `DateTime.Now` với cột `timestamp without time zone`. Hiện nhất quán và chạy đúng trên máy dev, nhưng phụ thuộc giờ của máy chủ.
- Deploy lên server chạy UTC thì Daily Ledger lệch 7 tiếng: bữa ăn sau 17h rơi sang ngày hôm sau. `LedgerController` mặc định `DateTime.Now.Date`, `ledger.component.ts` tạo chuỗi ngày từ giờ máy người dùng — cả hai đều giả định server và client cùng múi giờ.
- Chọn một hướng và ghi vào tài liệu: (a) lưu UTC, quy đổi theo múi giờ người dùng khi cắt ngày; hoặc (b) chỉ phục vụ VN, bắt buộc server đặt `TZ=Asia/Ho_Chi_Minh`.
- `JwtService` đổi `expires` sang `DateTime.UtcNow`, theo quy ước JWT.
- Acceptance: có test cho mốc 23h và 00h30; đổi múi giờ máy chủ không làm đổi kết quả ledger của cùng một bữa ăn.

### TASK-01 — EF migration/snapshot và dữ liệu cũ

- Owner: __________
- Đối chiếu model với migration/snapshot. Hai migration mới nhất (`AddDebtResults`, `AddScanProcessingMetadata`) không có file `.Designer.cs` đi kèm.
- Regenerate snapshot/designer bằng EF tooling ở môi trường được phép.
- Chốt `ScanImage.OutputNutrition` optional.
- Review/backfill status cũ theo OutputNutrition.
- Quyết định backfill DebtResult lịch sử.
- Thêm unique index cho `Users.Email` trong cùng đợt migration này (xem TASK-20).
- Thêm index cho `ScanImages(UserId, CreatedAt)`. Scan history và Daily Ledger đều lọc theo đúng hai cột này, nhưng bảng hiện chỉ có khóa chính và khóa ngoại.
- Acceptance: migration idempotent, snapshot đúng, dữ liệu cũ truy nguyên được.

### TASK-02 — Scan state machine và confirmation idempotency

- Owner: __________
- Chốt transition processing/extracted/needs_confirmation/completed/failed/rejected.
- Trạng thái `extracted` hiện có trong `ScanStatuses` và trong tài liệu, nhưng **không bao giờ được gán**, và `api.models.ts` phía Angular cũng không khai báo. Quyết định dứt điểm: cài đặt hoặc bỏ khỏi hằng số và tài liệu.
- Không confirm lần hai hoặc tạo duplicate output. `DebtResults` có unique index trên `OutputNutritionId`, nên confirm lại sẽ vỡ ở tầng DB thay vì trả lỗi rõ ràng.
- Retry failed scan riêng.
- Audit user correction.
- Acceptance: mọi transition lỗi trả code chuẩn.

### TASK-03 — Gemini/provider hardening

- Owner: __________
- Named HttpClient `"Gemini"` trong `Program.cs` hiện **không được dùng**: `GeminiService` nhận `HttpClient` mặc định qua DI, nên timeout 60 giây không có tác dụng. Sửa để service lấy đúng named client.
- `GeminiService` đọc key qua `configuration["Gemini:ApiKey"]` trong khi `ProviderOptions` đã được bind sẵn nhưng không ai dùng. Thống nhất một đường.
- Timeout/cancellation/rate-limit/provider error.
- Null-safe parse candidates/parts/text.
- Trích thêm khối lượng tịnh/serving size cùng bảng dinh dưỡng (xem TASK-00).
- Thu nhỏ ảnh về khoảng 1024px trước khi gửi: nhãn vẫn đọc tốt, giảm chi phí và thời gian chờ.
- Validate API key/config khi startup.
- Không log raw image/key/password.
- `Confidence` hiện luôn là `null`, chỉ có `ConfidenceStatus` suy ra từ số trường thiếu. Hoặc định nghĩa confidence cho tử tế, hoặc bỏ hẳn trường số để không ai hiểu nhầm.

### TASK-10 — Khóa ownership ở biên Agent

- Owner: __________
- Inject `ICurrentUserContext` (đọc userId từ JWT claim server-side) vào `AgentToolBoundary`.
- Bỏ tham số `userId` khỏi mọi hàm của `IAgentToolBoundary`.
- `AgentScanFoodInput`/`AgentScanHistoryInput` tiếp tục không chứa userId hay bất kỳ định danh người dùng nào.
- Acceptance: Agent runtime không còn đường nào để truyền userId, kể cả khi userId đến từ output của LLM. Vi phạm bị bắt lúc biên dịch, không phải lúc chạy.

### TASK-15 — Bộ ảnh đánh giá độ chính xác AI

- Owner: __________
- Không cần viết code backend; chạy bằng một script nhỏ là đủ.
- 30–50 ảnh nhãn thật, đa dạng: chai, gói, hộp, nhãn tiếng Việt và tiếng Anh, ảnh chụp nghiêng hoặc thiếu sáng.
- Ghi đáp án đúng bằng tay cho từng ảnh (CSV hoặc JSON).
- Đo tỉ lệ đọc đúng theo từng trường (`energyKcal`, `sugarG`, ...), tách riêng lỗi "đọc sai số" và lỗi "không đọc được".
- Dùng lại bộ này làm dữ liệu regression cho TASK-04 và mỗi lần sửa prompt hoặc đổi model.
- Acceptance: có bảng số liệu độ chính xác theo từng trường, chạy lại được bất cứ lúc nào.

### TASK-04 — Viết bộ test

- Owner: __________
- Unit: Debt Engine, parser, state, validation, rule version.
- Integration: login, ownership, scan, confirmation, reject, ledger, pagination.
- Regression: API v1/legacy alias/HealthInvoice, và ba lỗi của TASK-00.
- Dùng bộ ảnh của TASK-15 làm dữ liệu regression cho phần trích xuất.
- Chỉ viết test ở task code; người có môi trường chạy sau.
- Frontend hiện **chưa có test nào**, dù `package.json` đã cài `vitest` và `jsdom`, và `angular.json` đã khai báo target `test`. Phủ tối thiểu `auth.interceptor`, `NutriDetApiService` và luồng confirmation.

## P1 — hoàn thiện API/client/vận hành

### TASK-05 — API v1 chính thức và deprecation

- Owner: __________
- Quyết định thêm `/api/v1/login`.
- Chuẩn hóa toàn bộ naming Exercise/HealthInvoice; bỏ `ExcerciseController` trùng với `ExerciseController`.
- `InvokeController.GetAllInvoke` trả **cùng một danh sách hai lần**: `items` và `listInvoke`, kèm `totalItems` và `total`. Payload lịch sử bị gấp đôi. Chốt thời hạn bỏ alias cũ và sửa `PagedScanHistory` phía Angular theo.
- `PATCH /exercise/{id}/completion` hiện **lật trạng thái** (`IsDone = !IsDone`) nên không idempotent: gọi lại lần hai là quay về cũ. Đổi sang nhận trạng thái mong muốn trong body.
- `HealthInvoiceDetailDto` trả cả `AssumptionsJson`/`MissingFieldsJson` dạng chuỗi thô lẫn bản đã parse trong `Processing`. Bỏ bớt một đường.
- Ghi thời hạn route legacy.
- Mỗi item trong lịch sử kèm đầy đủ `visuals` và `exercises`, dù màn hình danh sách chỉ hiển thị vài trường. Rút gọn DTO cho danh sách, giữ bản đầy đủ cho màn hình chi tiết.
- `DailyLedgerDto.DebtRuleVersion` lấy rule **hiện tại** cho cả ngày, trong khi mỗi item mang `debtRuleVersion` riêng. Khi rule đổi version, phần tổng và phần chi tiết sẽ nói hai điều khác nhau. Chốt ý nghĩa của trường cấp ngày, hoặc bỏ nó.
- Đồng bộ Swagger/API docs. `Program.cs` đang gọi `AddSwaggerGen` hai lần.

### TASK-06 — Angular cleanup

- Owner: __________
- **Nút Logout trong `main-layout.component.html` không gắn sự kiện**: hàm `logout()` có trong `MainLayout` nhưng thẻ `<button>Logout</button>` thiếu `(click)="logout()"`. Người dùng hiện không đăng xuất được.
- Tên người dùng và hạng thành viên đang hardcode trong sidebar ("Sáng Nguyễn", "Premium Member"). Lấy từ `GET /api/profile`.
- Chưa có route guard: `/scan`, `/ledger`, `/invoke-list` vào được khi chưa đăng nhập, chỉ vỡ khi API trả 401.
- 401 đang xử lý rải rác, chỉ `scan.component` chuyển về `/login`. Gom về `auth.interceptor`.
- `angular.json` **không có `fileReplacements`**, nên `environment.prod.ts` chưa bao giờ được dùng; bản production vẫn gọi `https://localhost:7090/api`. Khai báo fileReplacements và sửa URL thật.
- `app.config.ts` không được dùng: `main.ts` tự khai providers riêng. Bỏ một trong hai.
- Xóa `any` còn lại; hiển thị error/traceId.
- Hiển thị lại ảnh đã quét sau TASK-14.
- Weekly/monthly ledger nếu MVP yêu cầu (cần TASK-16 trước; xem thêm TASK-13).

### TASK-20 — Tài khoản: unique email, đăng ký, đổi mật khẩu

- Owner: __________
- `Users.Email` chưa có unique index; `GetUserForLoginAsync` dùng `FirstOrDefaultAsync` nên hai dòng cùng email sẽ đăng nhập vào tài khoản bất kỳ. Thêm index trong TASK-01.
- `AuthController` chỉ có `login` và `profile`: **không có đăng ký, không có đổi mật khẩu**. Chốt rõ đây là chủ ý (tài khoản tạo tay, có seed cho người chấm) hay là phần còn thiếu.
- Quyết định này ảnh hưởng TASK-00, vì việc chuyển mật khẩu cũ sang hash phụ thuộc tài khoản từ đâu ra.
- Acceptance: có đường tạo tài khoản lặp lại được cho môi trường mới, và tài liệu nói rõ cách làm.

### TASK-21 — Dọn code thừa

- Owner: __________
- `OutputNutritionVisualService` và `OutputNutritionExcerciseService` inject `NutridetAiDbContext` nhưng không dùng.
- `OutputNutritionRepository.GetAllOutputNutritionsAsync` khai báo trả `OutputNutrition` không nullable nhưng dùng `FirstOrDefaultAsync`.
- Nhiều property `string` trong Models thiếu giá trị mặc định dù project bật `<Nullable>enable</Nullable>`.
- Rà lại dependency frontend không dùng tới (`marked`, Tailwind nằm cạnh Bootstrap).
- Acceptance: build không còn cảnh báo nullable mới.

### TASK-07 — Production hardening

- Owner: __________
- CORS đang hardcode `http://localhost:53935`; đưa origin ra cấu hình theo môi trường.
- Validate `Jwt:Key` lúc khởi động như `DefaultConnection` đang làm, và kiểm **độ dài tối thiểu 32 byte** vì HmacSha256 đòi key 256 bit.
- Named HttpClient + timeout/cancellation (xem TASK-03).
- Retry giới hạn.
- Rate limit login/upload, và trần số lần quét mỗi người mỗi ngày.
- Structured logging/audit log.
- Object storage ảnh, nối tiếp TASK-14.
- Health check DB/provider.

## P2 — Agent

### TASK-12 — Chốt phạm vi Agent

- Owner: __________
- Trả lời bằng văn bản: Agent làm được gì mà nút bấm trên web không làm được. Nếu không trả lời được thì chưa làm Agent.
- Viết 5–10 câu người dùng thật sẽ hỏi, kèm kết quả mong đợi cho từng câu.
- Từ danh sách câu hỏi suy ra danh sách tool. Sáu tool hiện tại đang map 1-1 với sáu endpoint, tức là danh sách API chứ chưa phải danh sách năng lực.
- Acceptance: bảng ánh xạ câu hỏi → tool → dữ liệu cần. Tool không phục vụ câu hỏi nào thì bỏ khỏi MVP.

### TASK-08 — Agent runtime MVP, chỉ đọc

- Owner: __________
- Phạm vi: ba tool chỉ đọc — `GetDailyLedgerAsync`, `GetScanHistoryAsync`, `GetDebtEngineRule`.
- Nhiệm vụ duy nhất: giải thích hóa đơn và nhật ký trong ngày (món nào đóng góp nhiều nhất, vì sao điểm cao).
- Không có tool ghi ở bước này. Nhờ vậy bỏ được toàn bộ rủi ro idempotency, chuyển trạng thái scan và xác nhận.
- Gọi qua `IAgentToolBoundary`; không truy cập EF/repository/user khác.
- Instructions rõ; thiếu dữ liệu thì hỏi lại, không đoán.
- Acceptance: eval của TASK-09 đạt trước khi mở Agent cho người dùng.

### TASK-09 — Guardrails và evals

- Owner: __________
- Làm song song với TASK-08 và là điều kiện chấp nhận của TASK-08, không phải việc làm sau.
- Medical boundary: Health Damage Score là heuristic sản phẩm. Nguyên tắc này phải nằm trong system prompt, không chỉ nằm trong tài liệu.
- Input relevance/safety/PII.
- Tool authorization.
- Human handoff.
- Eval cases: thiếu field, provider lỗi, retry, hỏi dữ liệu người khác, rule đổi version, và câu hỏi y tế (bệnh nền, thuốc, thai kỳ).
- Acceptance: bộ eval chạy lại được sau mỗi lần sửa prompt.

### TASK-13 — Agent mở rộng: tool ghi

- Owner: __________
- Chỉ bắt đầu sau khi TASK-08 chạy ổn định.
- Thêm `ScanFoodAsync`/`ConfirmNutritionAsync` vào phạm vi Agent.
- Ghi món bằng mô tả chữ, không có ảnh: cần tool mới, bước ước lượng khẩu phần và xác nhận của người dùng trước khi ghi.
- Ledger tuần/tháng để trả lời câu hỏi so sánh theo thời gian.
- Acceptance: mọi thao tác ghi đều idempotent, có xác nhận của người dùng và audit được ai/khi nào/ghi gì.

## Definition of Done trước Agent

- [ ] TASK-00 đã sửa, có test và đã đối chiếu nhãn thật.
- [ ] Database trắng vẫn ra đủ visual và exercise (TASK-17).
- [ ] Không response nào lộ chi tiết nội bộ ra client (TASK-18).
- [ ] Ảnh quét được lưu và xem lại được (TASK-14).
- [ ] Múi giờ đã chốt và ghi vào tài liệu (TASK-16).
- [ ] Migration/snapshot đã được regenerate và verify.
- [ ] Scan state machine/idempotency rõ, trạng thái `extracted` đã chốt.
- [ ] Provider timeout/error/null handling hoàn chỉnh, named client dùng đúng.
- [ ] Confirmation/reject có audit.
- [ ] DebtResult + RuleVersion truy nguyên được.
- [ ] `IAgentToolBoundary` không nhận userId từ caller.
- [ ] Có bộ ảnh đánh giá và số đo độ chính xác theo từng trường (TASK-15).
- [ ] API v1 là contract chính, không còn trả trùng dữ liệu.
- [ ] Angular typed client không còn API call rải rác; logout và route guard chạy được.
- [ ] Error response thống nhất.
- [ ] Test đã được viết và người phụ trách môi trường đã chạy xác minh.
- [ ] Truy vấn lịch sử và ledger có index phù hợp.
- [ ] Production hardening cơ bản hoàn tất.
- [ ] Phạm vi Agent đã chốt bằng văn bản (TASK-12).
- [ ] Guardrails và eval đạt trước khi mở Agent cho người dùng.

> Flutter/mobile **ngoài phạm vi Giai đoạn 2**, không có task trong file này. Chỉ xem xét ở một giai đoạn tương lai sau khi backend/Agent ổn định.

## Dependency

```text
TASK-01 → TASK-02 → TASK-05 → TASK-06
TASK-03 → TASK-02
TASK-17 → TASK-15
TASK-18 → TASK-04
TASK-00 + TASK-01 + TASK-02 → TASK-04
TASK-15 → TASK-04
TASK-14 → TASK-07
TASK-16 → TASK-06
TASK-01 → TASK-20
TASK-04 + TASK-05 → TASK-07
TASK-02 + TASK-04 + TASK-05 → TASK-08
TASK-10 → TASK-08
TASK-12 → TASK-08
TASK-09 song song TASK-08, và là điều kiện mở Agent
TASK-08 → TASK-13
```

TASK-15 chụp ảnh bằng tay được nên không phải chờ TASK-14, nhưng có TASK-14 thì bộ ảnh tự lớn lên theo thời gian dùng thật. TASK-21 không chặn task nào.

## Nếu thời gian có hạn

P0 hiện có 11 task. Thứ tự cắt gọn đề xuất:

1. TASK-17 — rẻ nhất, mà không có nó thì demo trên máy khác mất hai tính năng chính.
2. TASK-00, TASK-14, TASK-16 — số liệu đúng, giữ được ảnh, chốt được ngày.
3. TASK-06 phần logout và route guard — nhỏ, nhưng người dùng đang không đăng xuất được.
4. TASK-01, TASK-02, TASK-03, TASK-18 — nền dữ liệu, provider và hợp đồng lỗi.
5. TASK-15 — không cần code, nhưng cho con số để bảo vệ đồ án.
6. TASK-10, TASK-12 — rẻ, nhưng quyết định hình dạng Agent.
7. TASK-08 + TASK-09 ở dạng hẹp nhất: một Agent chỉ đọc, làm một việc.
8. Phần còn lại của P1 và TASK-13 khi còn thời gian.

Một Agent hẹp chạy tốt thuyết phục hơn một Agent sáu tool làm dở.
