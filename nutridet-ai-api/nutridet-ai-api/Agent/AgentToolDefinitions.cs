namespace nutridet_ai_api.Agent
{
    // Khai báo 3 tool CHỈ ĐỌC cho Gemini function-calling (MVP).
    public static class AgentToolDefinitions
    {
        public const string GetDailyLedger = "get_daily_ledger";
        public const string GetScanHistory = "get_scan_history";
        public const string GetDebtEngineRule = "get_debt_engine_rule";

        public static object BuildTools()
        {
            return new object[]
            {
                new
                {
                    functionDeclarations = new object[]
                    {
                        new
                        {
                            name = GetDailyLedger,
                            description = "Lấy tổng hợp nhật ký dinh dưỡng trong một ngày của người dùng hiện tại.",
                            parameters = new
                            {
                                type = "object",
                                properties = new
                                {
                                    date = new
                                    {
                                        type = "string",
                                        description = "Ngày cần xem, định dạng YYYY-MM-DD. Bỏ trống = hôm nay."
                                    }
                                }
                            }
                        },
                        new
                        {
                            name = GetScanHistory,
                            description = "Lấy lịch sử các lần quét của người dùng hiện tại, có lọc ngày và phân trang.",
                            parameters = new
                            {
                                type = "object",
                                properties = new
                                {
                                    startDate = new { type = "string", description = "YYYY-MM-DD, tùy chọn." },
                                    endDate = new { type = "string", description = "YYYY-MM-DD, tùy chọn." },
                                    page = new { type = "integer", description = "Trang, mặc định 1." },
                                    pageSize = new { type = "integer", description = "Số mục mỗi trang, mặc định 10." }
                                }
                            }
                        },
                        new
                        {
                            name = GetDebtEngineRule,
                            description = "Lấy công thức Debt Engine hiện tại và phiên bản rule.",
                            parameters = new
                            {
                                type = "object",
                                properties = new { }
                            }
                        }
                    }
                }
            };
        }
    }
}
