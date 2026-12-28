
#nullable enable

namespace MagicHour
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class VideoImportCreateVideoRequestAssets
    {
        /// <summary>
        /// Video to import. The file_path returned by the upload urls API.<br/>
        /// Example: api-assets/id/1234.mp4
        /// </summary>
        /// <example>api-assets/id/1234.mp4</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("video_file_path")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string VideoFilePath { get; set; }

        /// <summary>
        /// Poster image shown for the video. The file_path returned by the upload urls API.<br/>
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
        /// Initializes a new instance of the <see cref="VideoImportCreateVideoRequestAssets" /> class.
        /// </summary>
        /// <param name="videoFilePath">
        /// Video to import. The file_path returned by the upload urls API.<br/>
        /// Example: api-assets/id/1234.mp4
        /// </param>
        /// <param name="imageFilePath">
        /// Poster image shown for the video. The file_path returned by the upload urls API.<br/>
        /// Example: api-assets/id/1234.png
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public VideoImportCreateVideoRequestAssets(
            string videoFilePath,
            string imageFilePath)
        {
            this.VideoFilePath = videoFilePath ?? throw new global::System.ArgumentNullException(nameof(videoFilePath));
            this.ImageFilePath = imageFilePath ?? throw new global::System.ArgumentNullException(nameof(imageFilePath));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="VideoImportCreateVideoRequestAssets" /> class.
        /// </summary>
        public VideoImportCreateVideoRequestAssets()
        {
        }

    }
}