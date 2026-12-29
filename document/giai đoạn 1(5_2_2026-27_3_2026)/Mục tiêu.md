# Giai đoạn 1 — Mục tiêu

**Thời gian:** 5/2/2026 – 27/3/2026

## Mục tiêu chính

Có một prototype chạy thông suốt từ đầu đến cuối, chứng minh ý tưởng khả thi:

```text
Upload ảnh → backend .NET → AI đọc nhãn → Health Invoice → lưu lịch sử
```

Ưu tiên trải nghiệm và tác động hành vi, nhưng dữ liệu dinh dưỡng vẫn phải có schema, trạng thái và giả định rõ ràng chứ không làm tạm bợ.

## Phạm vi đặt ra

### Backend

- Dựng project ASP.NET Core .NET 8 với PostgreSQL và EF Core.
- Nhận ảnh dạng multipart, giới hạn dung lượng, giới hạn định dạng.
- Gọi AI multimodal đọc nhãn dinh dưỡng và trả về JSON có cấu trúc.
- Lưu kết quả dinh dưỡng vào database.
- Quy đổi dinh dưỡng thành hình ảnh trực quan theo bảng rule.
- Quy đổi dinh dưỡng thành bài tập, cho phép đánh dấu đã hoàn thành.
- Xác thực bằng JWT, mỗi người chỉ thấy dữ liệu của mình.
- API lấy chi tiết một hóa đơn và danh sách hóa đơn có lọc.

### Frontend

- Web Angular với màn đăng nhập.
- Màn quét ảnh: chọn ảnh, xem trước, gửi lên.
- Màn hóa đơn sức khỏe.
- Danh sách hóa đơn theo người dùng.
- Layout dùng chung cho các màn.

## Ngoài phạm vi

- Ứng dụng di động.
- Gamification, chia sẻ mạng xã hội, kết nối thiết bị đeo.
- Agent hội thoại.
