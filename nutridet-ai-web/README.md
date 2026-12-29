# NutriDet Web

Angular Web client hiện tại cho NutriDebt AI.

## Màn hình

- Login.
- Upload/scan ảnh thực phẩm.
- Health Invoice.
- Nutrition confirmation/reject khi AI thiếu trường cốt lõi.
- Scan history có pagination/filter.
- Health Invoice detail.
- Daily Ledger.
- Exercise completion.

## Kiến trúc client

```text
features/* components
        ↓
core/services/nutridet-api.service.ts
        ↓
/api/v1 backend
```

Model typed nằm ở:

```text
src/app/core/models/api.models.ts
```

API service nằm ở:

```text
src/app/core/services/nutridet-api.service.ts
```

## Trạng thái scan được hỗ trợ

```text
processing
completed
needs_confirmation
failed
rejected
```

## Quy ước

- Không gọi URL API trực tiếp trong component mới; dùng `NutriDetApiService`.
- Không dùng `any` cho contract mới.
- Không tự tính Debt Engine ở frontend.
- Frontend chỉ hiển thị `ruleVersion` và kết quả backend.
- Angular được giữ làm web client trong giai đoạn backend hardening; Flutter chưa thay thế Angular.

## Việc còn lại

- Hoàn thiện typed model ở các component cũ còn `any`.
- Route guard/logout/error handling thống nhất.
- UX processing/failed/confirmation nâng cao.
- Weekly/monthly ledger nếu MVP yêu cầu.
