
#nullable enable

namespace MagicHour
{
    /// <summary>
    /// Provide the body and head images for head swap
    /// </summary>
    public sealed partial class HeadSwapCreateImageRequestAssets
    {
        /// <summary>
        /// Image that receives the swapped head. Use one of these [input file options](https://docs.magichour.ai/integration/inputs-and-outputs#input-files).<br/>
        /// - A direct file URL. The URL path must end in a supported extension. Keep any signed query parameters.<br/>
        /// - The `file_path` from a [completed upload](https://docs.magichour.ai/integration/inputs-and-outputs#upload-process) or a compatible [saved asset](https://docs.magichour.ai/integration/inputs-and-outputs#reuse-saved-assets) on the same account.<br/>
        /// Example: api-assets/id/1234.png
        /// </summary>
        /// <example>api-assets/id/1234.png</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("body_file_path")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string BodyFilePath { get; set; }

        /// <summary>
        /// Image of the head to place on the body. Use one of these [input file options](https://docs.magichour.ai/integration/inputs-and-outputs#input-files).<br/>
        /// - A direct file URL. The URL path must end in a supported extension. Keep any signed query parameters.<br/>
        /// - The `file_path` from a [completed upload](https://docs.magichour.ai/integration/inputs-and-outputs#upload-process) or a compatible [saved asset](https://docs.magichour.ai/integration/inputs-and-outputs#reuse-saved-assets) on the same account.<br/>
        /// Example: api-assets/id/5678.png
        /// </summary>
        /// <example>api-assets/id/5678.png</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("head_file_path")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string HeadFilePath { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="HeadSwapCreateImageRequestAssets" /> class.
        /// </summary>
        /// <param name="bodyFilePath">
        /// Image that receives the swapped head. Use one of these [input file options](https://docs.magichour.ai/integration/inputs-and-outputs#input-files).<br/>
        /// - A direct file URL. The URL path must end in a supported extension. Keep any signed query parameters.<br/>
        /// - The `file_path` from a [completed upload](https://docs.magichour.ai/integration/inputs-and-outputs#upload-process) or a compatible [saved asset](https://docs.magichour.ai/integration/inputs-and-outputs#reuse-saved-assets) on the same account.<br/>
        /// Example: api-assets/id/1234.png
        /// </param>
        /// <param name="headFilePath">
        /// Image of the head to place on the body. Use one of these [input file options](https://docs.magichour.ai/integration/inputs-and-outputs#input-files).<br/>
        /// - A direct file URL. The URL path must end in a supported extension. Keep any signed query parameters.<br/>
        /// - The `file_path` from a [completed upload](https://docs.magichour.ai/integration/inputs-and-outputs#upload-process) or a compatible [saved asset](https://docs.magichour.ai/integration/inputs-and-outputs#reuse-saved-assets) on the same account.<br/>
        /// Example: api-assets/id/5678.png
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public HeadSwapCreateImageRequestAssets(
            string bodyFilePath,
            string headFilePath)
        {
            this.BodyFilePath = bodyFilePath ?? throw new global::System.ArgumentNullException(nameof(bodyFilePath));
            this.HeadFilePath = headFilePath ?? throw new global::System.ArgumentNullException(nameof(headFilePath));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="HeadSwapCreateImageRequestAssets" /> class.
        /// </summary>
        public HeadSwapCreateImageRequestAssets()
        {
        }

    }
}