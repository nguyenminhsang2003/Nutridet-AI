# Integration test

Các test trong thư mục này dựng API thật bằng `WebApplicationFactory<Program>` và gọi qua HTTP. Chúng cần **một database PostgreSQL dành riêng cho test** (migration sẽ chạy trên đó, gồm cả seed rule).

## Chạy

1. Tạo một database test rỗng, ví dụ `nutridet_test`.
2. Đặt biến môi trường `NUTRIDET_TEST_DB` trỏ tới nó:

   Windows (PowerShell):
   ```powershell
   $env:NUTRIDET_TEST_DB = "Host=localhost;Database=nutridet_test;Username=postgres;Password=postgres"
   dotnet test
   ```
   Linux/macOS:
   ```bash
   NUTRIDET_TEST_DB="Host=localhost;Database=nutridet_test;Username=postgres;Password=postgres" dotnet test
   ```

3. Không đặt biến này thì các test tích hợp **tự bỏ qua (skip)**, `dotnet test` vẫn xanh nhờ các unit test.

## Phủ mục kiểm tra nào

- `AuthFlowTests`: register → login → profile; sai mật khẩu → 401; profile cần auth.
- `OwnershipTests`: user B không đọc được invoice/history của user A (mục 4.3).
- `ConfirmFlowTests`: confirm → ledger có dữ liệu; confirm lần hai → 422 (mục 2.4, 4.4); reject rồi confirm → 422 (mục 2.5).

## Còn lại (chưa tự động hoá)

- Luồng upload→Gemini→needs_confirmation cần mock provider; hiện test seed thẳng scan ở trạng thái `needs_confirmation` để kiểm phần sau Gemini.
- Rate limit (mục 4.6) kiểm tra tay, vì trong suite giới hạn được nới để các test khác không bị chặn.
