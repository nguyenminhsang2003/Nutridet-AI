using nutridet_ai_api.Infrastructure;

namespace nutridet_ai_api.Services
{
    public static class ScanFailureReason
    {
        public const string ProviderUnavailable = "Không thể kết nối dịch vụ phân tích. Vui lòng thử lại sau.";
        public const string InvalidProviderResponse = "Dịch vụ phân tích trả về dữ liệu không hợp lệ.";
        public const string ProcessingFailed = "Không thể hoàn tất phân tích ảnh.";
        public const string Canceled = "Quá trình phân tích đã bị hủy.";

        public static string ToClientMessage(Exception exception)
        {
            return exception switch
            {
                OperationCanceledException => Canceled,
                HttpRequestException => ProviderUnavailable,
                ProviderException provider when provider.IsTimeout => ProviderUnavailable,
                ProviderException => ProviderUnavailable,
                System.Text.Json.JsonException => InvalidProviderResponse,
                ScanProcessingException processing when processing.Message == ProviderUnavailable => ProviderUnavailable,
                ScanProcessingException processing when processing.Message == InvalidProviderResponse => InvalidProviderResponse,
                ScanProcessingException processing when processing.Message == Canceled => Canceled,
                _ => ProcessingFailed
            };
        }
    }
}
