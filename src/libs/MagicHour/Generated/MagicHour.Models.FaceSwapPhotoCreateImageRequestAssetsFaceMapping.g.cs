
#nullable enable

namespace MagicHour
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class FaceSwapPhotoCreateImageRequestAssetsFaceMapping
    {
        /// <summary>
        /// Use the exact face `path` returned by [Get face detection details](https://docs.magichour.ai/api-reference/files/get-face-detection-details) for the target image or video.<br/>
        /// Example: api-assets/id/0-0.png
        /// </summary>
        /// <example>api-assets/id/0-0.png</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("original_face")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string OriginalFace { get; set; }

        /// <summary>
        /// The face image that will be used to replace the face in the `original_face`. Use one of these [input file options](https://docs.magichour.ai/integration/inputs-and-outputs#input-files).<br/>
        /// - A direct file URL. The URL path must end in a supported extension. Keep any signed query parameters.<br/>
        /// - The `file_path` from a [completed upload](https://docs.magichour.ai/integration/inputs-and-outputs#upload-process) or a compatible [saved asset](https://docs.magichour.ai/integration/inputs-and-outputs#reuse-saved-assets) on the same account.<br/>
        /// Example: api-assets/id/1234.png
        /// </summary>
        /// <example>api-assets/id/1234.png</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("new_face")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string NewFace { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="FaceSwapPhotoCreateImageRequestAssetsFaceMapping" /> class.
        /// </summary>
        /// <param name="originalFace">
        /// Use the exact face `path` returned by [Get face detection details](https://docs.magichour.ai/api-reference/files/get-face-detection-details) for the target image or video.<br/>
        /// Example: api-assets/id/0-0.png
        /// </param>
        /// <param name="newFace">
        /// The face image that will be used to replace the face in the `original_face`. Use one of these [input file options](https://docs.magichour.ai/integration/inputs-and-outputs#input-files).<br/>
        /// - A direct file URL. The URL path must end in a supported extension. Keep any signed query parameters.<br/>
        /// - The `file_path` from a [completed upload](https://docs.magichour.ai/integration/inputs-and-outputs#upload-process) or a compatible [saved asset](https://docs.magichour.ai/integration/inputs-and-outputs#reuse-saved-assets) on the same account.<br/>
        /// Example: api-assets/id/1234.png
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public FaceSwapPhotoCreateImageRequestAssetsFaceMapping(
            string originalFace,
            string newFace)
        {
            this.OriginalFace = originalFace ?? throw new global::System.ArgumentNullException(nameof(originalFace));
            this.NewFace = newFace ?? throw new global::System.ArgumentNullException(nameof(newFace));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FaceSwapPhotoCreateImageRequestAssetsFaceMapping" /> class.
        /// </summary>
        public FaceSwapPhotoCreateImageRequestAssetsFaceMapping()
        {
        }

    }
}