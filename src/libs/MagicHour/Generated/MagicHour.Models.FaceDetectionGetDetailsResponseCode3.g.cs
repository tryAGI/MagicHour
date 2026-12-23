
#nullable enable

namespace MagicHour
{
    /// <summary>
    /// Machine-readable error code.<br/>
    /// - `insufficient_credits`: Follow `next_action` when present. The billing link in `message` opens the Developer Hub.<br/>
    /// - `subscription_required`: Start a subscription before retrying. On Free, a qualifying credit pack purchase or successful Auto Reload also gives Creator-level access on supported endpoints.<br/>
    /// - `plan_upgrade_required`: Upgrade the subscription plan before retrying. On Free, a qualifying credit pack purchase or successful Auto Reload also gives Creator-level models, durations and resolutions on supported endpoints.
    /// </summary>
    public enum FaceDetectionGetDetailsResponseCode3
    {
        /// <summary>
        /// Follow `next_action` when present. The billing link in `message` opens the Developer Hub.
        /// </summary>
        InsufficientCredits,
        /// <summary>
        /// Upgrade the subscription plan before retrying. On Free, a qualifying credit pack purchase or successful Auto Reload also gives Creator-level models, durations and resolutions on supported endpoints.
        /// </summary>
        PlanUpgradeRequired,
        /// <summary>
        /// Start a subscription before retrying. On Free, a qualifying credit pack purchase or successful Auto Reload also gives Creator-level access on supported endpoints.
        /// </summary>
        SubscriptionRequired,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class FaceDetectionGetDetailsResponseCode3Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this FaceDetectionGetDetailsResponseCode3 value)
        {
            return value switch
            {
                FaceDetectionGetDetailsResponseCode3.InsufficientCredits => "insufficient_credits",
                FaceDetectionGetDetailsResponseCode3.PlanUpgradeRequired => "plan_upgrade_required",
                FaceDetectionGetDetailsResponseCode3.SubscriptionRequired => "subscription_required",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static FaceDetectionGetDetailsResponseCode3? ToEnum(string value)
        {
            return value switch
            {
                "insufficient_credits" => FaceDetectionGetDetailsResponseCode3.InsufficientCredits,
                "plan_upgrade_required" => FaceDetectionGetDetailsResponseCode3.PlanUpgradeRequired,
                "subscription_required" => FaceDetectionGetDetailsResponseCode3.SubscriptionRequired,
                _ => null,
            };
        }
    }
}