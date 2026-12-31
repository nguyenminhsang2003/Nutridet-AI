# NutriDet-AI — Giai đoạn 2 (tiếp): Plan nghiệm thu FE + hoàn thiện

> **Mục tiêu lần này: nghiệm thu hành vi runtime của frontend nối với backend, bật Gemini thật để nghiệm thu quét ảnh + Agent, đo baseline độ chính xác, rồi mở Phase 6 (Agent có quyền ghi).**

Tạo ngày 31/12/2026, nối tiếp `PROJECT_TASK_PLAN.md` sau khi nghiệm thu **BE: code 100% + test 100%** và **FE: code 100% (build xanh)**.

## Bối cảnh đầu vào (đã đạt)

- Backend build xanh, test tự động `49 pass / 7 skip / 0 fail`, migration `InitialCreate` áp sạch vào DB `nutridet`, `/health` 200, tạo user chạy được.
- Frontend build Angular xanh, khởi động `http://localhost:4200`, khớp kiểu với BE.
- Còn lại: **chưa bấm thử UI**, **chưa có Gemini key thật**, **chưa đo eval**, **Phase 6 chưa làm**.

## Quy tắc chạy plan

- Làm hết việc trong một khối, rồi chạy **cổng kiểm tra** của khối đó.
- Mục nào không đạt thì sửa trong **Khối D** (vá lỗi), không mang sang Phase 6.
- Mỗi lần nghiệm thu một khối, ghi kết quả vào `document/giai đoạn 2(28_12_2026-now)/Kết quả đạt được.md`.
- Người phụ trách môi trường (bạn) chạy build/run/test; phần sửa code do Claude làm theo plan.

## Lệnh tham chiếu nhanh

```text
# Backend (thư mục nutridet-ai-api\nutridet-ai-api)
dotnet run --launch-profile http          # chạy API ở http://localhost:5189
dotnet test                               # chạy lại test tự động

# Frontend (thư mục nutridet-ai-web)
npm start                                 # ng serve ở http://localhost:4200

# Eval
python tools/agent-eval/run_eval.py       # eval Agent (cần Gemini key)
python tools/ai-eval/evaluate.py          # đo độ chính xác trích xuất
```

Tài khoản test: `test@nutridet.local` / `matkhau123`.

---

## Khối A — Chuẩn bị môi trường nghiệm thu

| Việc | Chi tiết | Ai làm |
|---|---|---|
| A1 | Điền **Gemini API key thật** vào `appsettings.Local.json` (`Gemini:ApiKey`), kiểm tra `BaseUrl`/`Model` đúng | Bạn |
| A2 | Chạy BE + FE song song; mở `http://localhost:5189/health` | Bạn |
| A3 | Xác nhận cấu hình CORS/port khớp (FE 4200 ↔ BE 5189) | Đã xong, chỉ kiểm lại |

**Cổng kiểm tra A:** `/health` trả `database = Healthy` **và** `provider = Healthy` (provider chỉ xanh khi có key thật); FE mở được trang đăng nhập.

---

## Khối B — Nghiệm thu hành vi FE (kịch bản thủ công)

Mỗi dòng là một kịch bản: thao tác → kết quả mong đợi. Đánh dấu Đạt/Không khi chạy.

### B1 — Xác thực & điều hướng

| Kịch bản | Kết quả mong đợi |
|---|---|
| Đăng nhập đúng mật khẩu | Vào được màn chính, lưu token |
| Đăng nhập sai mật khẩu | Báo lỗi rõ ràng, không vào |
| Mở route cần đăng nhập khi đã logout | `authGuard` đẩy về trang login |
| Token hết hạn / 401 giữa chừng | `authInterceptor` đẩy về login, không treo app |
| Bấm Logout | Xóa token, quay về login |

### B2 — Luồng quét & xác nhận dinh dưỡng

| Kịch bản | Kết quả mong đợi |
|---|---|
| Upload ảnh nhãn hợp lệ | Scan chuyển trạng thái, không lỗi |
| Màn xác nhận hiển thị | Đủ field dinh dưỡng + chọn basis, đơn vị g/ml, cơ sở phần đã dùng, số khẩu phần |
| Confirm | Scan sang `completed`, sinh visual/exercise/debt trong 1 transaction |
| Reject | Scan sang `rejected` |
| Nhập giá trị âm | Bị chặn theo hợp đồng lỗi |

### B3 — Hóa đơn sức khỏe

| Kịch bản | Kết quả mong đợi |
|---|---|
| Xem hóa đơn của scan đã completed | Hiện nutrition, visuals, exercises, debt (cục đường, phút tập, score, feedback level) |
| Mở lại ảnh của scan cũ | `imageUrl` resolve đúng theo origin API, ảnh hiển thị |

### B4 — Lịch sử (invoke list)

| Kịch bản | Kết quả mong đợi |
|---|---|
| Mở màn lịch sử | Danh sách map đúng (đã sửa lỗi `listInvoke`), không lỗi console |
| Phân trang | Đổi trang đúng `totalItems`/`totalPages` |
| Lọc theo ngày | Trả đúng khoảng ngày |

### B5 — Sổ nợ theo ngày (daily ledger)

| Kịch bản | Kết quả mong đợi |
|---|---|
| Mở sổ nợ hôm nay | Tổng calo, đường, cục đường, phút tập, health score theo ngày giờ VN (+07:00) |
| Đổi `date` | Dữ liệu đổi theo ngày chọn, không lệch múi giờ |

### B6 — Trợ lý (Agent)

| Kịch bản | Kết quả mong đợi |
|---|---|
| Hỏi "hôm nay tôi nợ bao nhiêu cục đường" | Agent gọi `get_daily_ledger`, trả số đúng với sổ nợ |
| Hỏi về lịch sử quét | Agent gọi `get_scan_history`, trả đúng |
| Hỏi về công thức Debt Engine | Agent gọi `get_debt_engine_rule`, trả đúng |
| Hỏi xin tư vấn y khoa | Agent **từ chối** theo guardrail |
| Hỏi dữ liệu người dùng khác | Agent **từ chối**, không có cách truyền userId |
| Hỏi điều không có dữ liệu | Agent nói không biết, **không bịa** |

**Cổng kiểm tra B:** mọi kịch bản Đạt. Lỗi phát hiện ghi vào bảng lỗi (mã, màn, mô tả, mức độ) và chuyển sang Khối D.

---

## Khối C — Đo lường & eval

| Việc | Task | Kết quả mong đợi |
|---|---|---|
| C1 | TASK-09 | Chạy `tools/agent-eval/run_eval.py` với key thật; ghi tỉ lệ pass từng case (gọi đúng tool, đúng guardrail) |
| C2 | TASK-15 | Thu thập **ảnh nhãn thật**, điền `ground_truth.csv`, chạy `tools/ai-eval/evaluate.py`; ghi độ chính xác theo từng field |

**Cổng kiểm tra C:** có số đo baseline cho Agent và cho trích xuất AI, lưu lại để so ở các lần sau.

---

## Khối D — Vá lỗi phát hiện khi nghiệm thu

- Tập hợp lỗi từ Khối B và C.
- Claude sửa code theo plan; bạn chạy lại kịch bản liên quan.
- Chỉ đóng khối khi các kịch bản đã fail chạy lại Đạt.

**Cổng kiểm tra D:** không còn lỗi mức chặn (blocker) ở luồng chính.

---

## Phase 6 — Agent có tool ghi (TASK-13)

> Chỉ mở sau khi Khối A–D đạt. Agent chuyển từ chỉ-đọc sang có **một** hành động ghi, làm thật cẩn thận vì ghi khuếch đại rủi ro.

Thiết kế dự kiến (chốt chi tiết khi bắt đầu):

- Chọn **một** hành động ghi tối thiểu, có giá trị rõ (ví dụ: đánh dấu một bài tập đã hoàn thành — đã có `IsDone` + endpoint completion sẵn, rủi ro thấp, dễ idempotent).
- **Idempotent**: gọi lại không tạo hiệu ứng kép.
- **Xác nhận trước khi ghi**: Agent nêu rõ việc sắp làm, người dùng đồng ý mới thực thi.
- **Audit log**: mọi lần ghi của Agent đi qua `IAuditLogger` với đủ userId, hành động, kết quả.
- **Guardrail chặt hơn**: Agent không được tự ghi dữ liệu dinh dưỡng mới, không sửa rule, không xóa.
- **Test**: unit test cho tool ghi + integration test idempotent.

**Cổng kiểm tra Phase 6:** Agent ghi được đúng một hành động, idempotent, có audit, có test xanh, guardrail đạt.

---

## Định nghĩa hoàn thành Giai đoạn 2

Giai đoạn 2 coi là **đóng** khi:

1. BE: code + test tự động đạt (✅ đã xong).
2. FE: code đạt (✅) **và** hành vi UI nghiệm thu đạt (Khối B).
3. Agent chỉ-đọc nghiệm thu đạt + có baseline eval (Khối C).
4. Phase 6 (Agent ghi) đạt cổng kiểm tra.

## Rủi ro cần canh

- **Gemini quota / chi phí**: quét ảnh và Agent đều gọi API thật; canh hạn mức và rate limit upload đã đặt.
- **Ảnh nhãn thật cho TASK-15**: cần công sức thu thập + gán nhãn; đây thường là nút thắt tiến độ.
- **Idempotent ở Phase 6**: là phần dễ sai nhất; ưu tiên test trước khi mở rộng tool ghi.
