
#nullable enable

namespace MagicHour
{
    /// <summary>
    /// Success
    /// </summary>
    public sealed partial class EstimateVideoResponse
    {
        /// <summary>
        /// Credits a create request with these fields charges.<br/>
        /// Example: 150
        /// </summary>
        /// <example>150</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("estimated_credits")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int EstimatedCredits { get; set; }

        /// <summary>
        /// Model used for `estimated_credits`. Only returned for `image-to-video` and `text-to-video`.<br/>
        /// Example: ltx-2.5
        /// </summary>
        /// <example>ltx-2.5</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        public string? Model { get; set; }

        /// <summary>
        /// Resolution used for `estimated_credits`. Only returned for `image-to-video` and `text-to-video`.<br/>
        /// Example: 480p
        /// </summary>
        /// <example>480p</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("resolution")]
        public string? Resolution { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EstimateVideoResponse" /> class.
        /// </summary>
        /// <param name="estimatedCredits">
        /// Credits a create request with these fields charges.<br/>
        /// Example: 150
        /// </param>
        /// <param name="model">
        /// Model used for `estimated_credits`. Only returned for `image-to-video` and `text-to-video`.<br/>
        /// Example: ltx-2.5
        /// </param>
        /// <param name="resolution">
        /// Resolution used for `estimated_credits`. Only returned for `image-to-video` and `text-to-video`.<br/>
        /// Example: 480p
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EstimateVideoResponse(
            int estimatedCredits,
            string? model,
            string? resolution)
        {
            this.EstimatedCredits = estimatedCredits;
            this.Model = model;
            this.Resolution = resolution;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EstimateVideoResponse" /> class.
        /// </summary>
        public EstimateVideoResponse()
        {
        }

    }
}