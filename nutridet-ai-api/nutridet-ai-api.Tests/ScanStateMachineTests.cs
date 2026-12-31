using nutridet_ai_api.Infrastructure;
using nutridet_ai_api.Models;
using Xunit;

namespace nutridet_ai_api.Tests
{
    public class ScanStateMachineTests
    {
        [Fact]
        public void EnsureCanConfirm_Allows_NeedsConfirmation()
        {
            ScanStateMachine.EnsureCanConfirm(ScanStatuses.NeedsConfirmation); // không ném
        }

        [Theory]
        [InlineData("processing")]
        [InlineData("completed")]
        [InlineData("rejected")]
        [InlineData("failed")]
        public void EnsureCanConfirm_Rejects_OtherStatuses(string status)
        {
            Assert.Throws<DomainException>(() => ScanStateMachine.EnsureCanConfirm(status));
        }

        [Theory]
        [InlineData("processing", "extracted")]
        [InlineData("processing", "failed")]
        [InlineData("extracted", "needs_confirmation")]
        [InlineData("extracted", "completed")]
        [InlineData("needs_confirmation", "completed")]
        [InlineData("needs_confirmation", "rejected")]
        [InlineData("failed", "processing")]
        [InlineData("failed", "failed")]
        public void EnsureCanTransition_Allows_ValidTransitions(string from, string to)
        {
            ScanStateMachine.EnsureCanTransition(from, to); // không ném
        }

        [Theory]
        [InlineData("completed", "processing")]
        [InlineData("rejected", "completed")]
        [InlineData("processing", "completed")]
        [InlineData("completed", "failed")]
        public void EnsureCanTransition_Rejects_InvalidTransitions(string from, string to)
        {
            var ex = Assert.Throws<DomainException>(() => ScanStateMachine.EnsureCanTransition(from, to));
            Assert.Equal("scan_state_invalid", ex.Code);
        }

        [Fact]
        public void EnsureCanRetry_Allows_Failed_Only()
        {
            ScanStateMachine.EnsureCanRetry(ScanStatuses.Failed);
            Assert.Throws<DomainException>(() => ScanStateMachine.EnsureCanRetry(ScanStatuses.Completed));
        }
    }
}
