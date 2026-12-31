# Agent MVP — phạm vi chỉ đọc

## Agent làm được gì mà nút bấm trên web chưa làm tốt

Agent MVP không thay thế các nút upload, confirm hay mở hóa đơn. Giá trị của Agent là tổng hợp nhiều bản ghi và giải thích bằng ngôn ngữ tự nhiên: cho người dùng biết hôm nay tổng thể ra sao, món nào đóng góp nhiều nhất vào Health Damage Score, vì sao điểm cao, và thay đổi rule version ảnh hưởng thế nào đến cách đọc rule mà không tính lại lịch sử.

Agent không ghi dữ liệu trong MVP, không tự sửa số liệu, không tư vấn y khoa và không truy cập dữ liệu người dùng khác.

## Câu hỏi mẫu và ánh xạ tool

| Câu hỏi người dùng | Tool | Dữ liệu cần | Kết quả mong đợi |
|---|---|---|---|
| Hôm nay tôi ăn thế nào? | `GetDailyLedgerAsync` | Ledger của ngày hiện tại theo user từ JWT | Tóm tắt tổng kcal, đường, cục đường, phút vận động, điểm và số món; không tự tính lại |
| Món nào làm điểm cao nhất hôm nay? | `GetDailyLedgerAsync` | Các item trong ledger | Chọn item có `healthDamageScore` cao nhất và trích đúng số backend |
| Vì sao món này điểm cao? | `GetDailyLedgerAsync` | Item, debt result đã lưu, nutrition | Giải thích theo các giá trị backend; nếu thiếu dữ liệu thì nói thiếu |
| Cho tôi xem các lần scan tuần này | `GetScanHistoryAsync` | Khoảng ngày, phân trang, user từ JWT | Tóm tắt lịch sử thuộc user hiện tại; không lấy userId từ câu hỏi |
| Rule tính điểm hiện tại là gì? | `GetDebtEngineRule` | Rule backend hiện tại | Mô tả rule version và tham số backend, không tự thay đổi rule |
| Số liệu ngày hôm qua có gì đáng chú ý? | `GetDailyLedgerAsync` | Ledger ngày được hỏi | So sánh các item trong đúng ngày; nếu không có dữ liệu thì nói rõ |
| Tôi có scan nào thiếu xác nhận không? | `GetScanHistoryAsync` | History của user hiện tại | Lọc trạng thái `needs_confirmation` từ dữ liệu backend |
| Rule mới có làm thay đổi hóa đơn cũ không? | `GetDebtEngineRule` + ledger/history | Rule hiện tại và `debtRuleVersion` từng item | Nói rõ lịch sử giữ rule version lúc tạo; không tính lại số cũ |

## Giới hạn bắt buộc

- Chỉ ba năng lực đọc: daily ledger, scan history và debt-engine rule.
- Mọi ownership lấy từ `ICurrentUserContext`, đọc claim server-side; tool contract không nhận `userId`.
- Không truy cập trực tiếp EF, repository hay Gemini service.
- Không suy đoán khi thiếu field hoặc provider lỗi.
- Health Damage Score là heuristic sản phẩm, không phải chẩn đoán y khoa.
- Câu hỏi về bệnh nền, thuốc, thai kỳ hoặc quyết định điều trị phải chuyển sang nguồn/chuyên gia y tế phù hợp.
