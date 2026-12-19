
#nullable enable

namespace MagicHour
{
    /// <summary>
    /// What the account owner can do about the rejection, when the API knows more than the error code says. Currently only present for `insufficient_credits` on video, image, or audio creation requests from an account with Auto Reload on. `check_balance` means a refill is processing. Resubmit the same request once the account balance covers it.
    /// </summary>
    public sealed partial class AiQrCodeGeneratorCreateImageResponseNextAction
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::MagicHour.JsonConverters.AiQrCodeGeneratorCreateImageResponseNextActionTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::MagicHour.AiQrCodeGeneratorCreateImageResponseNextActionType Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::MagicHour.JsonConverters.AiQrCodeGeneratorCreateImageResponseNextActionReasonJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::MagicHour.AiQrCodeGeneratorCreateImageResponseNextActionReason Reason { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AiQrCodeGeneratorCreateImageResponseNextAction" /> class.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="reason"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AiQrCodeGeneratorCreateImageResponseNextAction(
            global::MagicHour.AiQrCodeGeneratorCreateImageResponseNextActionType type,
            global::MagicHour.AiQrCodeGeneratorCreateImageResponseNextActionReason reason)
        {
            this.Type = type;
            this.Reason = reason;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AiQrCodeGeneratorCreateImageResponseNextAction" /> class.
        /// </summary>
        public AiQrCodeGeneratorCreateImageResponseNextAction()
        {
        }

    }
}