# Giai đoạn 2 — Mục tiêu

**Thời gian:** 28/12/2026 – nay

## Nguyên tắc xuất phát

Tiếp tục trên code của giai đoạn 1, **không làm lại từ đầu**. Trọng tâm là dọn nền tảng và chuẩn hóa hợp đồng trước khi thêm tính năng lớn.

## Mục tiêu

1. Ổn định backend .NET 8 + PostgreSQL / EF Core.
2. Chốt vòng đời scan và kết quả AI có cấu trúc.
3. Đồng bộ migration và snapshot, xử lý dữ liệu cũ.
4. Chuẩn hóa API v1, hợp đồng lỗi và client Angular có kiểu rõ ràng.
5. Lưu `DebtResult` và `RuleVersion` để truy nguyên được, lịch sử không bị tính lại khi đổi công thức.
6. Hoàn thiện bảo mật, quyền sở hữu dữ liệu, validation và hardening cho production.
7. Viết bộ test để người phụ trách môi trường chạy xác minh.
8. Chuẩn bị Agent runtime qua một biên gọi riêng.
9. Chỉ cân nhắc Flutter sau khi backend, API và Agent đã ổn.

## Nguyên tắc không được phá

- Không phá dữ liệu lịch sử khi dọn nền tảng.
- Không đổi công thức Debt Engine mà không đổi `RuleVersion`.
- Không cho Agent truy cập trực tiếp EF hay repository.
- Không để AI tự quyết định business logic.
- Health Damage Score là heuristic sản phẩm, không phải chẩn đoán y khoa.

## Ngoài phạm vi

Flutter và mobile không nằm trong giai đoạn 2.

## Điều kiện để coi là xong

Công việc chi tiết và Definition of Done nằm trong `PROJECT_TASK_PLAN.md` ở thư mục gốc.
