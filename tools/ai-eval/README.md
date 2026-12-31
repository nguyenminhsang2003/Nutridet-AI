# Bộ ảnh đánh giá độ chính xác AI (TASK-15)

Mục tiêu: đo xem Gemini đọc nhãn dinh dưỡng đúng bao nhiêu phần, **theo từng trường**, và tách riêng hai loại lỗi: *đọc sai số* và *không đọc được*. Có con số này thì mỗi lần sửa prompt hoặc đổi model đều so sánh được, và đồ án có chương "đánh giá" bằng số liệu thật.

## Các bước

1. **Chụp 30–50 nhãn thật.** Đa dạng: chai, lon, gói, hộp; nhãn tiếng Việt và tiếng Anh; vài ảnh chụp nghiêng hoặc thiếu sáng để thấy giới hạn. Đặt tên file dễ nhận (ví dụ `coca-330ml.jpg`).

2. **Ghi đáp án đúng bằng tay** vào `ground_truth.csv` (copy từ `ground_truth.template.csv`). Mỗi dòng một ảnh. Ghi đúng **basis** của bảng trên nhãn (`per100` / `perServing`), đừng tự quy đổi ra cả gói — ở đây ta chỉ chấm bước AI đọc, chưa chấm bước tính khẩu phần. Trường nào nhãn không có thì để trống.

3. **Cho AI đọc từng ảnh**, ghi kết quả vào `predictions.csv` cùng định dạng cột. Hai cách:
   - Gọi API `POST /api/v1/scan-image/upload` cho từng ảnh, lấy giá trị AI **vừa đọc** (trước khi quy đổi khẩu phần), điền vào CSV.
   - Hoặc gọi thẳng Gemini bằng đúng prompt trong `GeminiService` rồi điền.
   Giữ nguyên `basis`/`basisUnit` mà AI trả về để so cùng cơ sở với đáp án.

4. **Chạy đo:**
   ```bash
   python3 evaluate.py ground_truth.csv predictions.csv
   ```
   Tùy chọn dung sai (mặc định lệch tuyệt đối ≤ 0.5 hoặc ≤ 5%):
   ```bash
   python3 evaluate.py ground_truth.csv predictions.csv --abs 1 --rel 0.1
   ```

## Kết quả đọc ra

Script in bảng theo từng trường với số lượng **đọc đúng / đọc sai / không đọc được** và độ chính xác, cộng hai chỉ số tổng: *tỉ lệ đọc được* và *tỉ lệ đọc đúng*. Lưu lại bảng này làm mốc; mỗi lần đổi prompt/model thì chạy lại và so.

## Ghi chú

- `ground_truth.template.csv` và `predictions.template.csv` chỉ là ví dụ định dạng; số trong đó là minh hoạ, không phải dữ liệu thật.
- Script chỉ dùng thư viện chuẩn của Python 3, không cần cài gì thêm.
- Bộ ảnh này cũng dùng lại làm dữ liệu regression cho TASK-04 khi chấm phần trích xuất.
