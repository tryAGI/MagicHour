
#nullable enable

namespace MagicHour
{
    /// <summary>
    ///
    /// </summary>
    public enum VideoProjectsListResponseNextActionReason
    {
        /// <summary>
        ///
        /// </summary>
        AutoReloadPending,
        /// <summary>
        ///
        /// </summary>
        PaymentFailed,
        /// <summary>
        ///
        /// </summary>
        SpendingLimitReached,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class VideoProjectsListResponseNextActionReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this VideoProjectsListResponseNextActionReason value)
        {
            return value switch
            {
                VideoProjectsListResponseNextActionReason.AutoReloadPending => "auto_reload_pending",
                VideoProjectsListResponseNextActionReason.PaymentFailed => "payment_failed",
                VideoProjectsListResponseNextActionReason.SpendingLimitReached => "spending_limit_reached",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static VideoProjectsListResponseNextActionReason? ToEnum(string value)
        {
            return value switch
            {
                "auto_reload_pending" => VideoProjectsListResponseNextActionReason.AutoReloadPending,
                "payment_failed" => VideoProjectsListResponseNextActionReason.PaymentFailed,
                "spending_limit_reached" => VideoProjectsListResponseNextActionReason.SpendingLimitReached,
                _ => null,
            };
        }
    }
}