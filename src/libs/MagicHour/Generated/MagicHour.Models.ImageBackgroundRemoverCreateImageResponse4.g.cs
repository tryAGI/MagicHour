
#nullable enable

namespace MagicHour
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ImageBackgroundRemoverCreateImageResponse4
    {
        /// <summary>
        /// Machine-readable error code.<br/>
        /// - `insufficient_credits`: Follow `next_action` when present. The billing link in `message` opens the Developer Hub.<br/>
        /// - `subscription_required`: Start a subscription before retrying. On Free, a qualifying credit pack purchase or successful Auto Reload also gives Creator-level access on supported endpoints.<br/>
        /// - `plan_upgrade_required`: Upgrade the subscription plan before retrying. On Free, a qualifying credit pack purchase or successful Auto Reload also gives Creator-level models, durations and resolutions on supported endpoints.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::MagicHour.JsonConverters.ImageBackgroundRemoverCreateImageResponseCode3JsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::MagicHour.ImageBackgroundRemoverCreateImageResponseCode3 Code { get; set; }

        /// <summary>
        /// Human-readable error message.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Message { get; set; }

        /// <summary>
        /// Credits missing from the account balance for this request. Only present for `insufficient_credits`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("credit_shortfall")]
        public double? CreditShortfall { get; set; }

        /// <summary>
        /// Account balance when the request was checked. Only present for `insufficient_credits`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("credits_available")]
        public double? CreditsAvailable { get; set; }

        /// <summary>
        /// Credits the request costs. Resubmit the same request once the account balance from `GET /v1/account` reaches this. Only present for `insufficient_credits`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("credits_required")]
        public double? CreditsRequired { get; set; }

        /// <summary>
        /// Recovery for `insufficient_credits` when an Auto Reload refill is processing, paused, or blocked by its monthly limit.<br/>
        /// - `check_balance`: A refill is processing. Check `GET /v1/account`.<br/>
        /// - `update_payment_method`: Open the billing link in `message`, update the payment method in Auto Reload, and turn it back on.<br/>
        /// - `buy_credits`: The monthly limit blocked this refill. Use the billing link in `message` to buy a one-time credit pack.<br/>
        /// Resubmit the same request once `GET /v1/account` reports enough `credits` to cover the rejection's `credits_required`. If the rejection omits that field, estimate the same request first.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("next_action")]
        public global::MagicHour.ImageBackgroundRemoverCreateImageResponseNextAction? NextAction { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ImageBackgroundRemoverCreateImageResponse4" /> class.
        /// </summary>
        /// <param name="code">
        /// Machine-readable error code.<br/>
        /// - `insufficient_credits`: Follow `next_action` when present. The billing link in `message` opens the Developer Hub.<br/>
        /// - `subscription_required`: Start a subscription before retrying. On Free, a qualifying credit pack purchase or successful Auto Reload also gives Creator-level access on supported endpoints.<br/>
        /// - `plan_upgrade_required`: Upgrade the subscription plan before retrying. On Free, a qualifying credit pack purchase or successful Auto Reload also gives Creator-level models, durations and resolutions on supported endpoints.
        /// </param>
        /// <param name="message">
        /// Human-readable error message.
        /// </param>
        /// <param name="creditShortfall">
        /// Credits missing from the account balance for this request. Only present for `insufficient_credits`.
        /// </param>
        /// <param name="creditsAvailable">
        /// Account balance when the request was checked. Only present for `insufficient_credits`.
        /// </param>
        /// <param name="creditsRequired">
        /// Credits the request costs. Resubmit the same request once the account balance from `GET /v1/account` reaches this. Only present for `insufficient_credits`.
        /// </param>
        /// <param name="nextAction">
        /// Recovery for `insufficient_credits` when an Auto Reload refill is processing, paused, or blocked by its monthly limit.<br/>
        /// - `check_balance`: A refill is processing. Check `GET /v1/account`.<br/>
        /// - `update_payment_method`: Open the billing link in `message`, update the payment method in Auto Reload, and turn it back on.<br/>
        /// - `buy_credits`: The monthly limit blocked this refill. Use the billing link in `message` to buy a one-time credit pack.<br/>
        /// Resubmit the same request once `GET /v1/account` reports enough `credits` to cover the rejection's `credits_required`. If the rejection omits that field, estimate the same request first.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ImageBackgroundRemoverCreateImageResponse4(
            global::MagicHour.ImageBackgroundRemoverCreateImageResponseCode3 code,
            string message,
            double? creditShortfall,
            double? creditsAvailable,
            double? creditsRequired,
            global::MagicHour.ImageBackgroundRemoverCreateImageResponseNextAction? nextAction)
        {
            this.Code = code;
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
            this.CreditShortfall = creditShortfall;
            this.CreditsAvailable = creditsAvailable;
            this.CreditsRequired = creditsRequired;
            this.NextAction = nextAction;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ImageBackgroundRemoverCreateImageResponse4" /> class.
        /// </summary>
        public ImageBackgroundRemoverCreateImageResponse4()
        {
        }

    }
}