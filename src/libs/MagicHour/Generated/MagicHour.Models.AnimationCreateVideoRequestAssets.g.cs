
#nullable enable

namespace MagicHour
{
    /// <summary>
    /// Provide the assets for animation.<br/>
    /// Example: {"audio_source":"file","audio_file_path":"api-assets/id/1234.mp3","image_file_path":"api-assets/id/1234.png"}
    /// </summary>
    public sealed partial class AnimationCreateVideoRequestAssets
    {
        /// <summary>
        /// Optionally add an audio source if you'd like to incorporate audio into your video<br/>
        /// Example: file
        /// </summary>
        /// <example>file</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("audio_source")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::MagicHour.JsonConverters.AnimationCreateVideoRequestAssetsAudioSourceJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::MagicHour.AnimationCreateVideoRequestAssetsAudioSource AudioSource { get; set; }

        /// <summary>
        /// The path of the input audio. This field is required if `audio_source` is `file`. Use one of these [input file options](https://docs.magichour.ai/integration/inputs-and-outputs#input-files).<br/>
        /// - A direct file URL. The URL path must end in a supported extension. Keep any signed query parameters.<br/>
        /// - The `file_path` from a [completed upload](https://docs.magichour.ai/integration/inputs-and-outputs#upload-process) or a compatible [saved asset](https://docs.magichour.ai/integration/inputs-and-outputs#reuse-saved-assets) on the same account.<br/>
        /// Example: api-assets/id/1234.mp3
        /// </summary>
        /// <example>api-assets/id/1234.mp3</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("audio_file_path")]
        public string? AudioFilePath { get; set; }

        /// <summary>
        /// Using a youtube video as the input source. This field is required if `audio_source` is `youtube`
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("youtube_url")]
        public string? YoutubeUrl { get; set; }

        /// <summary>
        /// An initial image to use a the first frame of the video. Use one of these [input file options](https://docs.magichour.ai/integration/inputs-and-outputs#input-files).<br/>
        /// - A direct file URL. The URL path must end in a supported extension. Keep any signed query parameters.<br/>
        /// - The `file_path` from a [completed upload](https://docs.magichour.ai/integration/inputs-and-outputs#upload-process) or a compatible [saved asset](https://docs.magichour.ai/integration/inputs-and-outputs#reuse-saved-assets) on the same account.<br/>
        /// Example: api-assets/id/1234.png
        /// </summary>
        /// <example>api-assets/id/1234.png</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("image_file_path")]
        public string? ImageFilePath { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AnimationCreateVideoRequestAssets" /> class.
        /// </summary>
        /// <param name="audioSource">
        /// Optionally add an audio source if you'd like to incorporate audio into your video<br/>
        /// Example: file
        /// </param>
        /// <param name="audioFilePath">
        /// The path of the input audio. This field is required if `audio_source` is `file`. Use one of these [input file options](https://docs.magichour.ai/integration/inputs-and-outputs#input-files).<br/>
        /// - A direct file URL. The URL path must end in a supported extension. Keep any signed query parameters.<br/>
        /// - The `file_path` from a [completed upload](https://docs.magichour.ai/integration/inputs-and-outputs#upload-process) or a compatible [saved asset](https://docs.magichour.ai/integration/inputs-and-outputs#reuse-saved-assets) on the same account.<br/>
        /// Example: api-assets/id/1234.mp3
        /// </param>
        /// <param name="youtubeUrl">
        /// Using a youtube video as the input source. This field is required if `audio_source` is `youtube`
        /// </param>
        /// <param name="imageFilePath">
        /// An initial image to use a the first frame of the video. Use one of these [input file options](https://docs.magichour.ai/integration/inputs-and-outputs#input-files).<br/>
        /// - A direct file URL. The URL path must end in a supported extension. Keep any signed query parameters.<br/>
        /// - The `file_path` from a [completed upload](https://docs.magichour.ai/integration/inputs-and-outputs#upload-process) or a compatible [saved asset](https://docs.magichour.ai/integration/inputs-and-outputs#reuse-saved-assets) on the same account.<br/>
        /// Example: api-assets/id/1234.png
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AnimationCreateVideoRequestAssets(
            global::MagicHour.AnimationCreateVideoRequestAssetsAudioSource audioSource,
            string? audioFilePath,
            string? youtubeUrl,
            string? imageFilePath)
        {
            this.AudioSource = audioSource;
            this.AudioFilePath = audioFilePath;
            this.YoutubeUrl = youtubeUrl;
            this.ImageFilePath = imageFilePath;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AnimationCreateVideoRequestAssets" /> class.
        /// </summary>
        public AnimationCreateVideoRequestAssets()
        {
        }

    }
}