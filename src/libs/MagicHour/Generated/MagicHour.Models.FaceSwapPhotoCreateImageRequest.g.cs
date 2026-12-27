
#nullable enable

namespace MagicHour
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class FaceSwapPhotoCreateImageRequest
    {
        /// <summary>
        /// Give your image a custom name for easy identification.<br/>
        /// Default Value: Face Swap - dateTime<br/>
        /// Example: My Face Swap image
        /// </summary>
        /// <example>My Face Swap image</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// 1k and higher require a paid account. Omit this field to keep the default resolution limit and flat rate.<br/>
        /// Example: 640px
        /// </summary>
        /// <example>640px</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("resolution")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::MagicHour.JsonConverters.FaceSwapPhotoCreateImageRequestResolutionJsonConverter))]
        public global::MagicHour.FaceSwapPhotoCreateImageRequestResolution? Resolution { get; set; }

        /// <summary>
        /// Provide the assets for face swap photo<br/>
        /// Example: {"face_swap_mode":"all-faces","source_file_path":"api-assets/id/1234.png","target_file_path":"api-assets/id/1234.png"}
        /// </summary>
        /// <example>{"face_swap_mode":"all-faces","source_file_path":"api-assets/id/1234.png","target_file_path":"api-assets/id/1234.png"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("assets")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::MagicHour.FaceSwapPhotoCreateImageRequestAssets Assets { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="FaceSwapPhotoCreateImageRequest" /> class.
        /// </summary>
        /// <param name="assets">
        /// Provide the assets for face swap photo<br/>
        /// Example: {"face_swap_mode":"all-faces","source_file_path":"api-assets/id/1234.png","target_file_path":"api-assets/id/1234.png"}
        /// </param>
        /// <param name="name">
        /// Give your image a custom name for easy identification.<br/>
        /// Default Value: Face Swap - dateTime<br/>
        /// Example: My Face Swap image
        /// </param>
        /// <param name="resolution">
        /// 1k and higher require a paid account. Omit this field to keep the default resolution limit and flat rate.<br/>
        /// Example: 640px
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public FaceSwapPhotoCreateImageRequest(
            global::MagicHour.FaceSwapPhotoCreateImageRequestAssets assets,
            string? name,
            global::MagicHour.FaceSwapPhotoCreateImageRequestResolution? resolution)
        {
            this.Name = name;
            this.Resolution = resolution;
            this.Assets = assets ?? throw new global::System.ArgumentNullException(nameof(assets));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FaceSwapPhotoCreateImageRequest" /> class.
        /// </summary>
        public FaceSwapPhotoCreateImageRequest()
        {
        }

    }
}