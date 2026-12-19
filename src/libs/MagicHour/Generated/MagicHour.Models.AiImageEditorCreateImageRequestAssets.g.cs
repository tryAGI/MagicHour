
#nullable enable

namespace MagicHour
{
    /// <summary>
    /// Provide the assets for image edit
    /// </summary>
    public sealed partial class AiImageEditorCreateImageRequestAssets
    {
        /// <summary>
        /// Up to 10 images, including up to 5 saved references depending on the model. From `GET /v1/saved-items`, use `file_path` for a collage or a single image. Mention a single image by @name to use it as a reference. Otherwise it stays a plain photo. Use one of these [input file options](https://docs.magichour.ai/integration/inputs-and-outputs#input-files).<br/>
        /// - A direct file URL. The URL path must end in a supported extension. Keep any signed query parameters.<br/>
        /// - The `file_path` from a [completed upload](https://docs.magichour.ai/integration/inputs-and-outputs#upload-process) or a compatible [saved asset](https://docs.magichour.ai/integration/inputs-and-outputs#reuse-saved-assets) on the same account.<br/>
        /// Example: [api-assets/id/1234.png, saved-items/user-id/item-id/collage-3c1b71cc-4a48-44f9-9230-a2870083ea12.jpg]
        /// </summary>
        /// <example>[api-assets/id/1234.png, saved-items/user-id/item-id/collage-3c1b71cc-4a48-44f9-9230-a2870083ea12.jpg]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("image_file_paths")]
        public global::System.Collections.Generic.IList<string>? ImageFilePaths { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AiImageEditorCreateImageRequestAssets" /> class.
        /// </summary>
        /// <param name="imageFilePaths">
        /// Up to 10 images, including up to 5 saved references depending on the model. From `GET /v1/saved-items`, use `file_path` for a collage or a single image. Mention a single image by @name to use it as a reference. Otherwise it stays a plain photo. Use one of these [input file options](https://docs.magichour.ai/integration/inputs-and-outputs#input-files).<br/>
        /// - A direct file URL. The URL path must end in a supported extension. Keep any signed query parameters.<br/>
        /// - The `file_path` from a [completed upload](https://docs.magichour.ai/integration/inputs-and-outputs#upload-process) or a compatible [saved asset](https://docs.magichour.ai/integration/inputs-and-outputs#reuse-saved-assets) on the same account.<br/>
        /// Example: [api-assets/id/1234.png, saved-items/user-id/item-id/collage-3c1b71cc-4a48-44f9-9230-a2870083ea12.jpg]
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AiImageEditorCreateImageRequestAssets(
            global::System.Collections.Generic.IList<string>? imageFilePaths)
        {
            this.ImageFilePaths = imageFilePaths;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AiImageEditorCreateImageRequestAssets" /> class.
        /// </summary>
        public AiImageEditorCreateImageRequestAssets()
        {
        }

    }
}