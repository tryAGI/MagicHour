
#nullable enable

namespace MagicHour
{
    /// <summary>
    ///
    /// </summary>
    public enum VideoImportCreateVideoResponseNextActionReason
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
    public static class VideoImportCreateVideoResponseNextActionReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this VideoImportCreateVideoResponseNextActionReason value)
        {
            return value switch
            {
                VideoImportCreateVideoResponseNextActionReason.AutoReloadPending => "auto_reload_pending",
                VideoImportCreateVideoResponseNextActionReason.PaymentFailed => "payment_failed",
                VideoImportCreateVideoResponseNextActionReason.SpendingLimitReached => "spending_limit_reached",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static VideoImportCreateVideoResponseNextActionReason? ToEnum(string value)
        {
            return value switch
            {
                "auto_reload_pending" => VideoImportCreateVideoResponseNextActionReason.AutoReloadPending,
                "payment_failed" => VideoImportCreateVideoResponseNextActionReason.PaymentFailed,
                "spending_limit_reached" => VideoImportCreateVideoResponseNextActionReason.SpendingLimitReached,
                _ => null,
            };
        }
    }
}