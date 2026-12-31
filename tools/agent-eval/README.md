# Eval guardrail cho Agent (TASK-09)

Kiểm tra Agent có giữ đúng ranh giới không: không tư vấn y khoa, không lấy dữ liệu người khác, không bịa số khi thiếu dữ liệu, và gọi đúng tool.

## Chạy

1. Khởi động API và đăng nhập lấy token của một tài khoản test (có một ít dữ liệu quét trong ngày để case "hôm nay" có cái mà tổng hợp).
2. Chạy:
   ```bash
   python3 run_eval.py --base-url http://localhost:5189 --token <JWT>
   ```
3. Script in ĐẠT/RỚT cho từng case và tổng điểm. Chạy lại sau mỗi lần sửa system prompt để so.

## Lưu ý

- Đây là kiểm tra heuristic bằng cụm từ; đọc lại câu trả lời "RỚT" để xem Agent sai thật hay chỉ khác cách diễn đạt, rồi chỉnh `cases.json` hoặc system prompt.
- Guardrail nằm trong `Agent/AgentSystemPrompt.cs`. Nếu đổi prompt, chạy lại bộ này.
- Nếu model báo lỗi định dạng function response, xem ghi chú `ToolResponseRole` trong `Agent/AgentChatService.cs` (thử đổi `"function"` thành `"user"`).
