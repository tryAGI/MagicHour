
#nullable enable

namespace MagicHour
{
    /// <summary>
    /// Recovery for `insufficient_credits` when an Auto Reload refill is processing, paused, or blocked by its monthly limit.<br/>
    /// - `check_balance`: A refill is processing. Check `GET /v1/account`.<br/>
    /// - `update_payment_method`: Open the billing link in `message`, update the payment method in Auto Reload, and turn it back on.<br/>
    /// - `buy_credits`: The monthly limit blocked this refill. Use the billing link in `message` to buy a one-time credit pack.<br/>
    /// Resubmit the same request, including any `model` and `resolution` from the rejection, once `GET /v1/account` reports enough `credits` to cover the rejection's `credits_required`. If the rejection omits that field, estimate the same request first.
    /// </summary>
    public sealed partial class ImageBackgroundRemoverCreateImageResponseNextAction
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::MagicHour.JsonConverters.ImageBackgroundRemoverCreateImageResponseNextActionTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::MagicHour.ImageBackgroundRemoverCreateImageResponseNextActionType Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::MagicHour.JsonConverters.ImageBackgroundRemoverCreateImageResponseNextActionReasonJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::MagicHour.ImageBackgroundRemoverCreateImageResponseNextActionReason Reason { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ImageBackgroundRemoverCreateImageResponseNextAction" /> class.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="reason"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ImageBackgroundRemoverCreateImageResponseNextAction(
            global::MagicHour.ImageBackgroundRemoverCreateImageResponseNextActionType type,
            global::MagicHour.ImageBackgroundRemoverCreateImageResponseNextActionReason reason)
        {
            this.Type = type;
            this.Reason = reason;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ImageBackgroundRemoverCreateImageResponseNextAction" /> class.
        /// </summary>
        public ImageBackgroundRemoverCreateImageResponseNextAction()
        {
        }

    }
}