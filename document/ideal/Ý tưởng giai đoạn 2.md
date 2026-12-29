# Ý tưởng giai đoạn 2 — Nền vững trước, Agent sau

## Bối cảnh

Giai đoạn 1 dừng lại khi MVP đã chạy được nhưng còn nhiều chỗ chưa chắc chắn. Ngày 28/12/2026 clone lại repo và **tiếp tục trên chính code cũ, không làm lại từ đầu**.

## Ý tưởng trung tâm

Sản phẩm muốn tiến tới một **Agent** trò chuyện được với người dùng về chuyện ăn uống của họ. Nhưng Agent chỉ đáng tin khi phần nền bên dưới đã đúng.

Vì vậy thứ tự là: **dọn nền tảng → chuẩn hóa hợp đồng → rồi mới tới Agent**.

Lý do: Agent khuếch đại lỗi dữ liệu. Một con số sai hiển thị trên màn hình thì người dùng còn nghi ngờ; cũng con số đó được Agent nói ra thành một câu khẳng định tự tin thì người dùng tin ngay.

## Agent để làm gì

Agent chỉ đáng công khi làm được việc mà nút bấm trên web không làm được:

- **Ghi món không có nhãn** — "trưa nay tôi ăn phở bò tái", không có ảnh để quét.
- **So sánh theo thời gian** — "tuần này tôi tệ hơn tuần trước không?"
- **Giải thích con số** — "sao hôm nay điểm cao thế?", chỉ ra món nào đóng góp nhiều nhất.

Nếu Agent chỉ dịch câu nói thành lời gọi API thì nó chậm hơn và đắt hơn nút bấm, không đáng làm.

## Hình dung Agent MVP

Bắt đầu hẹp nhất có thể:

- **Ba tool, chỉ đọc**: sổ nợ theo ngày, lịch sử quét, đọc rule.
- **Một nhiệm vụ**: giải thích hóa đơn trong ngày.
- Không có tool ghi ở bước đầu, nhờ vậy bỏ được toàn bộ rủi ro về trạng thái và xác nhận.

Mở rộng sang tool ghi chỉ sau khi phần đọc chạy ổn.

## Nguyên tắc kỹ thuật

- LLM chỉ trích xuất và điều phối. **Business logic nằm ở backend**, không để AI tự tính chỉ số.
- Agent **không chạm** EF, repository hay Gemini service. Mọi lời gọi đi qua một biên riêng.
- Agent không có cách nào tự chọn người dùng. Danh tính lấy từ token phía server.
- Mọi thay đổi công thức Debt Engine phải đổi `RuleVersion`, lịch sử không bị tính lại.
- **Guardrail đi cùng Agent, không phải việc làm sau.** Agent sinh ra câu chữ về sức khỏe người dùng, nên ranh giới y khoa phải nằm trong chỉ dẫn của nó và có bộ ca kiểm tra chạy lại được.
