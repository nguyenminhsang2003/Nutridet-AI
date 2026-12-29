# Giai đoạn 2 — Kết quả đạt được

**Thời gian:** 28/12/2026 – nay · cập nhật lần cuối 29/12/2026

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
