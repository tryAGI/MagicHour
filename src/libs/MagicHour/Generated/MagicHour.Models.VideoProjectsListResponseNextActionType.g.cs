
#nullable enable

namespace MagicHour
{
    /// <summary>
    ///
    /// </summary>
    public enum VideoProjectsListResponseNextActionType
    {
        /// <summary>
        ///
        /// </summary>
        BuyCredits,
        /// <summary>
        ///
        /// </summary>
        CheckBalance,
        /// <summary>
        ///
        /// </summary>
        UpdatePaymentMethod,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class VideoProjectsListResponseNextActionTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this VideoProjectsListResponseNextActionType value)
        {
            return value switch
            {
                VideoProjectsListResponseNextActionType.BuyCredits => "buy_credits",
                VideoProjectsListResponseNextActionType.CheckBalance => "check_balance",
                VideoProjectsListResponseNextActionType.UpdatePaymentMethod => "update_payment_method",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static VideoProjectsListResponseNextActionType? ToEnum(string value)
        {
            return value switch
            {
                "buy_credits" => VideoProjectsListResponseNextActionType.BuyCredits,
                "check_balance" => VideoProjectsListResponseNextActionType.CheckBalance,
                "update_payment_method" => VideoProjectsListResponseNextActionType.UpdatePaymentMethod,
                _ => null,
            };
        }
    }
}