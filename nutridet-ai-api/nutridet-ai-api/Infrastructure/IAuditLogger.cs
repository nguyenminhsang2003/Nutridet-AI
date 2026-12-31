namespace nutridet_ai_api.Infrastructure
{
    // Ghi lại các hành động nhạy cảm (đăng nhập, đổi mật khẩu, xác nhận/từ chối scan)
    // dưới dạng log có cấu trúc để truy vết. Không ghi mật khẩu hay dữ liệu nhạy cảm.
    public interface IAuditLogger
    {
        void Record(string action, int? userId, string outcome, object? details = null);
    }
}
