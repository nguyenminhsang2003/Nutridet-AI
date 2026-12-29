# Giai đoạn 1 — Kết quả đạt được

**Thời gian:** 5/2/2026 – 27/3/2026 · **31 commit** · từ `349c647` đến `3ec823b`

## Mốc theo thời gian

| Thời gian | Làm được gì |
|---|---|
| 5/2 | Khởi tạo repo, dựng project backend, viết README đầu tiên |
| 12/2 | Model cho scan image; dựng web Angular; upload ảnh và gọi API |
| 24/2 – 3/3 | Làm lại model cho khớp thực tế, chỉnh DbContext |
| 4/3 | Lưu OutputNutrition vào database; giấu Gemini key khỏi source; cấu hình base URL cho frontend |
| 5/3 | Thêm `NutritionVisualRule` và `OutputNutritionVisual`; quy đổi dinh dưỡng thành hình ảnh trực quan |
| 11/3 – 12/3 | Thêm model Excercise; API lấy chi tiết hóa đơn; API lấy danh sách hóa đơn |
| 13/3 | Thêm JWT; bật authorize cho API; thêm bộ lọc cho danh sách hóa đơn |
| 16/3 | API đánh dấu đã hoàn thành một bài tập |
| 18/3 – 20/3 | Frontend: màn đăng nhập, layout dùng chung, màn hóa đơn, gắn token vào request |
| 23/3 | Sửa luồng đăng nhập và tham số truyền lên |
| 26/3 – 27/3 | Danh sách hóa đơn theo người dùng; đổi trạng thái bài tập trên giao diện |

## Đã có khi kết thúc

### Backend

- ASP.NET Core .NET 8 + PostgreSQL + EF Core, **8 migration**.
- Nhận ảnh multipart, giới hạn 10 MB, chấp nhận JPEG / PNG / WEBP.
- Gemini đọc nhãn dinh dưỡng, trả JSON có cấu trúc gồm 9 chỉ số.
- Lưu `OutputNutrition` theo từng lần quét.
- Quy đổi visual qua bảng `NutritionVisualRules`.
- Quy đổi bài tập qua bảng `NutritionExcerciseRules`, có đánh dấu hoàn thành.
- JWT, authorize, lọc dữ liệu theo người dùng.
- API chi tiết hóa đơn và danh sách hóa đơn có lọc.

### Frontend

- Web Angular: đăng nhập, quét ảnh, xem hóa đơn, danh sách hóa đơn, layout dùng chung.
- Interceptor tự gắn token vào mọi request.

## Dừng lại ở đâu

Giai đoạn 1 kết thúc **dang dở**. Những phần chưa làm xong:

- Chưa có Debt Engine tách riêng, chưa có `RuleVersion`, công thức nằm lẫn trong code.
- Chưa có sổ nợ theo ngày.
- Chưa có bước người dùng xác nhận khi AI đọc thiếu trường cốt lõi.
- Chưa có hợp đồng lỗi thống nhất giữa các endpoint.
- Chưa có test, chưa có hardening cho production.
- Chưa có lớp trung gian nào để sau này gắn Agent.

Những hạng mục này trở thành điểm xuất phát của giai đoạn 2.
