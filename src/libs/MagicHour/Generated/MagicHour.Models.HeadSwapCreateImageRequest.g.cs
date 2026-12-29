
#nullable enable

namespace MagicHour
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class HeadSwapCreateImageRequest
    {
        /// <summary>
        /// Give your image a custom name for easy identification.<br/>
        /// Default Value: Head Swap - dateTime<br/>
        /// Example: My Head Swap image
        /// </summary>
        /// <example>My Head Swap image</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Use `640px` or omit all size settings for Qwen Image 2.1. It keeps the body image's shape with a 640px long edge. In group photos it targets the largest detected person, and other people may also change. `1k` and `2k` use Qwen Edit and require a paid account.<br/>
        /// Example: 640px
        /// </summary>
        /// <example>640px</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("resolution")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::MagicHour.JsonConverters.HeadSwapCreateImageRequestResolutionJsonConverter))]
        public global::MagicHour.HeadSwapCreateImageRequestResolution? Resolution { get; set; }

        /// <summary>
        /// Provide the body and head images for head swap
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("assets")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::MagicHour.HeadSwapCreateImageRequestAssets Assets { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="HeadSwapCreateImageRequest" /> class.
        /// </summary>
        /// <param name="assets">
        /// Provide the body and head images for head swap
        /// </param>
        /// <param name="name">
        /// Give your image a custom name for easy identification.<br/>
        /// Default Value: Head Swap - dateTime<br/>
        /// Example: My Head Swap image
        /// </param>
        /// <param name="resolution">
        /// Use `640px` or omit all size settings for Qwen Image 2.1. It keeps the body image's shape with a 640px long edge. In group photos it targets the largest detected person, and other people may also change. `1k` and `2k` use Qwen Edit and require a paid account.<br/>
        /// Example: 640px
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public HeadSwapCreateImageRequest(
            global::MagicHour.HeadSwapCreateImageRequestAssets assets,
            string? name,
            global::MagicHour.HeadSwapCreateImageRequestResolution? resolution)
        {
            this.Name = name;
            this.Resolution = resolution;
            this.Assets = assets ?? throw new global::System.ArgumentNullException(nameof(assets));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="HeadSwapCreateImageRequest" /> class.
        /// </summary>
        public HeadSwapCreateImageRequest()
        {
        }

    }
}