# Ý tưởng giai đoạn 1 — Health Reality Mirror

## Định vị

NutriDebt AI là ứng dụng sức khỏe giúp người dùng **nhìn thấy cái giá** của một lựa chọn ăn uống, thay vì chỉ ghi lại con số calo.

Ứng dụng đóng vai một tấm gương phản chiếu hậu quả ước tính của món vừa ăn, để người dùng tự điều chỉnh hành vi.

## Vấn đề muốn giải quyết

- Người dùng khó hình dung ý nghĩa của gram đường và calo. Biết "35 g đường" nhưng không thấy nó nhiều hay ít.
- Nhập tay từng món tạo ma sát cao, dùng vài ngày là bỏ.
- Món ăn ngoài và đồ uống pha chế có thành phần khó ước tính.
- Người dùng thường **biết** con số nhưng không **cảm nhận** được hệ quả.

## Cách giải quyết

Chuyển dữ liệu dinh dưỡng thành đơn vị dễ cảm nhận:

| Chỉ số | Ý nghĩa |
|---|---|
| Sugar Cube Equivalent | Lượng đường quy ra số cục đường |
| Workout Debt | Số phút tập để "trả nợ" lượng đường đó |
| Health Damage Score | Điểm tổng hợp, có mức thấp / trung bình / cao |
| Visual Nutrition | Quy đổi từng chất thành hình ảnh trực quan |

Giảm ma sát bằng cách cho chụp ảnh nhãn thay vì nhập tay.

## Luồng hình dung

```text
Ảnh
→ AI đọc nhãn, trả dữ liệu có cấu trúc
→ kiểm tra, ghi lại giả định và trường còn thiếu
→ thiếu dữ liệu cốt lõi thì hỏi lại người dùng
→ Debt Engine
→ Health Invoice + sổ nợ theo ngày
```

## Nguyên tắc sản phẩm

- Cảm xúc hỗ trợ hiểu dữ liệu, nhưng không được biến heuristic thành chẩn đoán y khoa.
- Giá trị ước tính phải ghi rõ giả định, độ tin cậy và trường còn thiếu.
- Người dùng có quyền sửa hoặc từ chối kết quả AI.
- Feedback khuyến khích thay đổi nhỏ, **không phán xét**, không làm người dùng xấu hổ.
