
#nullable enable

namespace MagicHour
{
    /// <summary>
    /// Provide the assets for headshot photo
    /// </summary>
    public sealed partial class AiHeadshotGeneratorCreateImageRequestAssets
    {
        /// <summary>
        /// The image used to generate the headshot. This image must contain one detectable face. Use one of these [input file options](https://docs.magichour.ai/integration/inputs-and-outputs#input-files).<br/>
        /// - A direct file URL. The URL path must end in a supported extension. Keep any signed query parameters.<br/>
        /// - The `file_path` from a [completed upload](https://docs.magichour.ai/integration/inputs-and-outputs#upload-process) or a compatible [saved asset](https://docs.magichour.ai/integration/inputs-and-outputs#reuse-saved-assets) on the same account.<br/>
        /// Example: api-assets/id/1234.png
        /// </summary>
        /// <example>api-assets/id/1234.png</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("image_file_path")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ImageFilePath { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AiHeadshotGeneratorCreateImageRequestAssets" /> class.
        /// </summary>
        /// <param name="imageFilePath">
        /// The image used to generate the headshot. This image must contain one detectable face. Use one of these [input file options](https://docs.magichour.ai/integration/inputs-and-outputs#input-files).<br/>
        /// - A direct file URL. The URL path must end in a supported extension. Keep any signed query parameters.<br/>
        /// - The `file_path` from a [completed upload](https://docs.magichour.ai/integration/inputs-and-outputs#upload-process) or a compatible [saved asset](https://docs.magichour.ai/integration/inputs-and-outputs#reuse-saved-assets) on the same account.<br/>
        /// Example: api-assets/id/1234.png
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AiHeadshotGeneratorCreateImageRequestAssets(
            string imageFilePath)
        {
            this.ImageFilePath = imageFilePath ?? throw new global::System.ArgumentNullException(nameof(imageFilePath));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AiHeadshotGeneratorCreateImageRequestAssets" /> class.
        /// </summary>
        public AiHeadshotGeneratorCreateImageRequestAssets()
        {
        }

    }
}