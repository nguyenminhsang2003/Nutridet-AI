# Giai đoạn 2 — Kết quả đạt được

**Thời gian:** 28/12/2026 – nay · cập nhật lần cuối 31/12/2026

## NGHIỆM THU Giai đoạn 2 — đã chạy thật build + test + migration (31/12/2026, chiều)

Đây là lần đầu chạy thực tế toàn bộ pipeline, thay cho các mục "source chưa chạy" bên dưới.

**Backend — code 100% + test tự động 100%:**
- Build xanh cả solution (sau khi sửa 3 lỗi tồn đọng: duplicate Migration attribute ở `SeedNutritionRules`, `static` sai ở `GeminiService.BuildExtractionResult`, thiếu `using` cho `DomainException` ở `ScanImageRepository`).
- Test: **49 pass / 7 skip / 0 fail** (`nutridet-ai-api.Tests`).
- Migration: lịch sử EF cũ bị rối (hai migration `AddDebtResults`/`AddScanProcessingMetadata` thiếu `.Designer.cs` nên không bao giờ được áp) → **gộp về một migration gốc `InitialCreate`**. DB tạo mới sạch: đủ bảng, index, check-constraint; seed 9 rule visual + 2 rule exercise chuyển vào DbContext bằng `HasData`.
- `/health` trả 200; API khởi động `http://localhost:5189`; lệnh `--create-user` tạo user OK (hash mật khẩu đúng).

**Frontend — code 100%:**
- Build Angular xanh (sửa lỗi TS cuối: `invoke-list` tham chiếu field cũ `listInvoke`/`total` không còn trong `PagedScanHistory`).
- Khởi động `http://localhost:4200`, khớp kiểu với BE.

**Kết luận:** Phase 1–5 **đã qua cổng ở mức code + test tự động**.

**Chuyển sang plan kế tiếp (vẫn thuộc Giai đoạn 2):**
- Test hành vi UI của FE: đăng nhập + guard/interceptor, render lịch sử/sổ nợ, gọi màn Trợ lý.
- Điền Gemini API key thật → nghiệm thu quét ảnh + Agent; chạy eval Agent (TASK-09) với key thật.
- TASK-15 cần ảnh nhãn thật để đo độ chính xác trích xuất.
- Phase 6 (TASK-13, Agent có quyền ghi) vẫn hoãn tới khi nghiệm thu UI Phase 5 xong.

---

## Cập nhật Phase 5 — Agent MVP, source chưa chạy (31/12/2026)

- TASK-08: `AgentChatService` chạy vòng gọi tool với Gemini function-calling (3 tool chỉ đọc qua `IAgentToolBoundary`); endpoint `POST /api/v1/agent/chat`.
- TASK-09: guardrail trong `AgentSystemPrompt` (không tư vấn y khoa, không dữ liệu người khác, không bịa khi thiếu); eval `tools/agent-eval`.
- Frontend: màn "Trợ lý" (`features/agent`) gọi `/agent/chat`, có sẵn trong sidebar.
- Chưa build/chạy; cần xác minh định dạng function-calling của Gemini (xem `ToolResponseRole`).

---

## Cập nhật Phase 4 — source, chưa chạy xác minh (31/12/2026)

- Hardening (TASK-07): rate limit cho login (theo IP) và upload/scan (theo userId, trần mỗi ngày); health check `/health` kiểm tra database và cấu hình provider; lỗi 429 theo đúng `ApiErrorResponse`.
- Bộ test (TASK-04): project `nutridet-ai-api.Tests` (xUnit) với unit test cho DebtEngine, NutritionPortionCalculator (ca lon 330 ml), ScanStateMachine, NutritionCoreFieldsValidator, NutritionBasisValues, ConfigurationValidator. Đã thêm vào solution.
- Bộ ảnh đánh giá (TASK-15): `tools/ai-eval/` gồm `evaluate.py`, template ground-truth/predictions và README; đo độ chính xác theo từng trường.
- Chưa `dotnet restore`/`dotnet test`/build. Integration test (ownership, luồng scan→confirm→ledger) và logging/audit vẫn còn lại.

---

## Cập nhật triển khai tiếp theo — chưa chạy xác minh runtime

- Siết `NutritionPortionCalculator`: scan từ ảnh không còn tự suy ra phần đã dùng khi `consumedBasis` là `unknown`; confirm bắt buộc có cơ sở tiêu thụ và lượng hợp lệ; số khẩu phần được nhập được dùng để quy đổi.
- Giữ đúng `basis` của phần đã tiêu thụ sau khi quy đổi, không gán mọi kết quả nhân hệ số thành `wholePack`.
- UI confirm cho phép chọn `basis`, đơn vị `g/ml`, cơ sở phần đã dùng, lượng tiêu thụ, cùng khối lượng/dung tích cả gói và số khẩu phần trong gói.
- Tạo `wwwroot/scan-images` trước khi bật static files; frontend resolve `imageUrl` tương đối theo origin API để lịch sử/hóa đơn có thể mở lại ảnh.
- Upload ảnh đọc bytes một lần, lưu file sau đó; file dở dang bị xóa nếu ghi lỗi, ảnh của scan đã tồn tại thì giữ lại.
- Thời gian trả về chuyển sang `DateTimeOffset` kèm offset `+07:00`; frontend hiển thị theo `Asia/Ho_Chi_Minh`.
- Lỗi do framework sinh ra cũng theo đúng `ApiErrorResponse`: 400 model state qua `ApiBehaviorConfiguration`, 401 challenge và 403 forbidden qua `ApiAuthenticationEvents`.
- `LegacyPasswordMigrationService` nhận diện hash bằng `VerifyHashedPassword` thay vì so tiền tố chuỗi.
- Chuyển CORS sang cấu hình `Cors:AllowedOrigins` và bỏ đăng ký Swagger trùng.
- **Chưa chạy build/test/migration/acceptance**: theo `CLAUDE.md`, đây là các bước dành cho người phụ trách môi trường; lần thử shell hiện bị chặn do workspace thiếu dung lượng.

---

Các thay đổi source trên là phân tích tĩnh, chưa được coi là acceptance đạt cho tới khi chạy bộ kiểm tra theo phase.

## Cập nhật Phase 3 — source chưa chạy xác minh

- Angular: thêm `authGuard`, gom xử lý 401 vào `authInterceptor`, gắn Logout, dùng `appConfig` thống nhất providers, thêm production `fileReplacements` và bỏ alias history cũ.
- Backend: bật `/api/v1/login`/`profile`, profile typed, exercise completion nhận trạng thái mong muốn và legacy exercise route trả 410.
- Sidebar frontend lấy thông tin người dùng từ `GET /api/profile` thay vì hardcode.
- `environment.prod.ts` dùng placeholder `https://api.example.com/api`, cần thay bằng URL production thật trước khi build deploy.
- **Chưa chạy build/test/acceptance Phase 3** theo `CLAUDE.md`.

## Cập nhật Phase 2 — source chưa chạy xác minh

- Bổ sung `ScanStateMachine` và áp dụng vào repository để chặn transition scan bất hợp lệ; ghi lại `failed` lặp không tạo trạng thái mới.
- Gemini nhận `BaseUrl`/`Model` từ cấu hình; validate endpoint/model lúc startup; response JSON sai hoặc nutrition payload sai được map thành `provider_invalid_response`.
- Rà snapshot EF: bổ sung `DebtResult`, scan metadata, unique email và index `ScanImages(UserId, CreatedAt)`; chưa chạy EF tooling nên chưa kết luận snapshot/migration đã đạt.
- Cập nhật `PROJECT_TASK_PLAN.md` và `docs/DATABASE.md` theo trạng thái trên.
- **Chưa chạy build/test/migration/acceptance Phase 2** theo `CLAUDE.md` và do workspace shell thiếu dung lượng.

Clone lại repo ngày 28/12/2026 lúc 11:14 và tiếp tục trên code cũ.

## Backend

| Hạng mục | Chi tiết |
|---|---|
| Debt Engine tách tầng | `DebtEngineService`, `DebtEngineRuleService`, `DebtEngineOptions`, `DebtEngineController`. Công thức đọc từ cấu hình, có `RuleVersion` |
| Lưu kết quả Debt Engine | Model `DebtResult`, `DebtResultRepository`, migration `AddDebtResults`. Lịch sử không bị tính lại khi đổi công thức |
| Sổ nợ theo ngày | `LedgerService`, `LedgerController`, `DailyLedgerDto`. Tổng calo, đường, cục đường, phút tập và điểm trong ngày |
| Vòng đời scan | `ScanStatus`, `ScanRequiredFields`, `ScanMetadataParser`, migration `AddScanProcessingMetadata` |
| Xác nhận dinh dưỡng | `NutritionConfirmationRequest`. AI đọc thiếu trường cốt lõi thì chuyển `needs_confirmation` để người dùng sửa hoặc từ chối |
| Hợp đồng lỗi thống nhất | `ApiExceptionMiddleware`, `ApiValidationFilter`, `ApiErrorResponse`, có mã lỗi và `traceId` |
| API v1 | Thêm alias `/api/v1/...` cho toàn bộ endpoint; thêm `ExerciseController` viết đúng chính tả |
| Lớp Application | `ApplicationFacade` làm tầng use-case chung; `AgentToolBoundary` làm biên riêng cho Agent |
| DTO có kiểu rõ ràng | `HealthInvoiceDto`, `HealthInvoiceDetailDto`, `AiExtractionResultDto`, `ScanHistoryDto`, `ScanStatusDto`, `DailyLedgerDto` |
| Bảo mật | Mật khẩu chuyển sang lưu hash |

## Frontend

- Tầng API có kiểu: `api.models.ts` và `nutridet-api.service.ts`, thay cho việc gọi URL rải rác trong component.
- Màn **Daily Ledger** mới.
- Màn quét ảnh có thêm bước xác nhận dinh dưỡng.

## Tài liệu và quy trình — 29/12/2026

- Rà soát **toàn bộ** source backend, frontend và tài liệu; lập danh sách vấn đề cụ thể kèm vị trí trong code.
- Viết lại `PROJECT_TASK_PLAN.md` thành **20 task**, chia nhóm ưu tiên, có dependency và Definition of Done.
- Chốt hướng Agent: MVP là **Agent chỉ đọc, ba tool, một nhiệm vụ**; guardrail là điều kiện bắt buộc chứ không phải việc làm sau.
- Dọn 16 file tài liệu rỗng và các thư mục build.
- Sắp xếp lại toàn bộ tài liệu dự án.

## Commit

| Mã | Thời gian | Nội dung |
|---|---|---|
| `c4953e6` | 29/12/2026 11:59 | Add (BE+FE): add debt engine, daily ledger and scan confirmation |

## Đang làm

Công việc còn lại và thứ tự ưu tiên nằm trong `PROJECT_TASK_PLAN.md`.

## Cách ghi tiếp

Mỗi khi xong một mốc, thêm một dòng vào file này. Nếu quên ghi, dựng lại từ lịch sử commit:

```bash
git log --date=format:'%d/%m/%Y %H:%M' --pretty=format:'%ad | %s'
```
