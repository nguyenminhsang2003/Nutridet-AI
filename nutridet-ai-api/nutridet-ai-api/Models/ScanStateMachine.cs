using nutridet_ai_api.Infrastructure;

namespace nutridet_ai_api.Models
{
    public static class ScanStateMachine
    {
        public static void EnsureCanConfirm(string status)
        {
            if (!string.Equals(status, ScanStatuses.NeedsConfirmation, StringComparison.Ordinal))
            {
                throw new DomainException(
                    "Only scans with needs_confirmation status can be confirmed or rejected.",
                    "scan_state_invalid");
            }
        }

        public static void EnsureCanRetry(string status)
        {
            if (!string.Equals(status, ScanStatuses.Failed, StringComparison.Ordinal))
            {
                throw new DomainException(
                    "Only failed scans can be retried.",
                    "scan_state_invalid");
            }
        }

        public static void EnsureCanTransition(string currentStatus, string targetStatus)
        {
            var allowed = (currentStatus, targetStatus) switch
            {
                (ScanStatuses.Processing, ScanStatuses.Extracted) => true,
                (ScanStatuses.Processing, ScanStatuses.Failed) => true,
                (ScanStatuses.Extracted, ScanStatuses.NeedsConfirmation) => true,
                (ScanStatuses.Extracted, ScanStatuses.Completed) => true,
                (ScanStatuses.Extracted, ScanStatuses.Failed) => true,
                (ScanStatuses.NeedsConfirmation, ScanStatuses.Completed) => true,
                (ScanStatuses.NeedsConfirmation, ScanStatuses.Rejected) => true,
                (ScanStatuses.NeedsConfirmation, ScanStatuses.Failed) => true,
                (ScanStatuses.Failed, ScanStatuses.Processing) => true,
                (ScanStatuses.Failed, ScanStatuses.Failed) => true,
                _ => false
            };

            if (!allowed)
            {
                throw new DomainException(
                    $"Scan cannot transition from '{currentStatus}' to '{targetStatus}'.",
                    "scan_state_invalid");
            }
        }
    }
}
