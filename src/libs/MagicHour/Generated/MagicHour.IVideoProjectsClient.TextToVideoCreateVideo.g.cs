#nullable enable

namespace MagicHour
{
    public partial interface IVideoProjectsClient
    {
        /// <summary>
        /// Text-to-Video<br/>
        /// Generate a video from a text prompt. A prompt-only request needs `style.prompt` and `end_seconds`. Some models also support media `references`.<br/>
        /// Sign in to [run a sample in the API Playground](https://magichour.ai/developer?tab=playground&amp;tool=text-to-video&amp;ref=docs-api-reference-playground&amp;utm_source=docs&amp;utm_medium=referral&amp;utm_campaign=api-reference) without an API key. Running the sample uses credits.<br/>
        /// Use the returned `id` to [check the project](https://docs.magichour.ai/api-reference/video-projects/get-video-details) until its status is `complete`, then get the result from `downloads`.<br/>
        /// Credits are charged when the job is queued (`credits_charged` in the response). Failed jobs are refunded.<br/>
        /// See [Text-to-Video](https://magichour.ai/products/text-to-video) for examples.
        /// </summary>
        /// <param name="idempotencyKey">
        /// A unique string for this request, such as a UUID. Sending the same key again within 24 hours returns the original project instead of creating and charging for a new one. A key applies across all video, image, and audio endpoints on your account, so use a new key for every project.<br/>
        /// Example: 5f3c1b9e-8a41-4a0e-9d3e-2f6a1c7b9e10
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::MagicHour.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///      --url https://api.magichour.ai/v1/text-to-video \<br/>
        ///      --header 'accept: application/json' \<br/>
        ///      --header "authorization: Bearer $MAGIC_HOUR_API_KEY" \<br/>
        ///      --header 'content-type: application/json' \<br/>
        ///      --data '<br/>
        /// {<br/>
        ///   "end_seconds": 5,<br/>
        ///   "aspect_ratio": "16:9",<br/>
        ///   "model": "ltx-2.5",<br/>
        ///   "resolution": "480p",<br/>
        ///   "style": {<br/>
        ///     "prompt": "a dog running"<br/>
        ///   }<br/>
        /// }<br/>
        /// '
        /// </remarks>
        global::System.Threading.Tasks.Task<global::MagicHour.TextToVideoCreateVideoResponse> TextToVideoCreateVideoAsync(

            global::MagicHour.TextToVideoCreateVideoRequest request,
            string? idempotencyKey = default,
            global::MagicHour.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Text-to-Video<br/>
        /// Generate a video from a text prompt. A prompt-only request needs `style.prompt` and `end_seconds`. Some models also support media `references`.<br/>
        /// Sign in to [run a sample in the API Playground](https://magichour.ai/developer?tab=playground&amp;tool=text-to-video&amp;ref=docs-api-reference-playground&amp;utm_source=docs&amp;utm_medium=referral&amp;utm_campaign=api-reference) without an API key. Running the sample uses credits.<br/>
        /// Use the returned `id` to [check the project](https://docs.magichour.ai/api-reference/video-projects/get-video-details) until its status is `complete`, then get the result from `downloads`.<br/>
        /// Credits are charged when the job is queued (`credits_charged` in the response). Failed jobs are refunded.<br/>
        /// See [Text-to-Video](https://magichour.ai/products/text-to-video) for examples.
        /// </summary>
        /// <param name="idempotencyKey">
        /// A unique string for this request, such as a UUID. Sending the same key again within 24 hours returns the original project instead of creating and charging for a new one. A key applies across all video, image, and audio endpoints on your account, so use a new key for every project.<br/>
        /// Example: 5f3c1b9e-8a41-4a0e-9d3e-2f6a1c7b9e10
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::MagicHour.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///      --url https://api.magichour.ai/v1/text-to-video \<br/>
        ///      --header 'accept: application/json' \<br/>
        ///      --header "authorization: Bearer $MAGIC_HOUR_API_KEY" \<br/>
        ///      --header 'content-type: application/json' \<br/>
        ///      --data '<br/>
        /// {<br/>
        ///   "end_seconds": 5,<br/>
        ///   "aspect_ratio": "16:9",<br/>
        ///   "model": "ltx-2.5",<br/>
        ///   "resolution": "480p",<br/>
        ///   "style": {<br/>
        ///     "prompt": "a dog running"<br/>
        ///   }<br/>
        /// }<br/>
        /// '
        /// </remarks>
        global::System.Threading.Tasks.Task<global::MagicHour.AutoSDKHttpResponse<global::MagicHour.TextToVideoCreateVideoResponse>> TextToVideoCreateVideoAsResponseAsync(

            global::MagicHour.TextToVideoCreateVideoRequest request,
            string? idempotencyKey = default,
            global::MagicHour.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Text-to-Video<br/>
        /// Generate a video from a text prompt. A prompt-only request needs `style.prompt` and `end_seconds`. Some models also support media `references`.<br/>
        /// Sign in to [run a sample in the API Playground](https://magichour.ai/developer?tab=playground&amp;tool=text-to-video&amp;ref=docs-api-reference-playground&amp;utm_source=docs&amp;utm_medium=referral&amp;utm_campaign=api-reference) without an API key. Running the sample uses credits.<br/>
        /// Use the returned `id` to [check the project](https://docs.magichour.ai/api-reference/video-projects/get-video-details) until its status is `complete`, then get the result from `downloads`.<br/>
        /// Credits are charged when the job is queued (`credits_charged` in the response). Failed jobs are refunded.<br/>
        /// See [Text-to-Video](https://magichour.ai/products/text-to-video) for examples.
        /// </summary>
        /// <param name="idempotencyKey">
        /// A unique string for this request, such as a UUID. Sending the same key again within 24 hours returns the original project instead of creating and charging for a new one. A key applies across all video, image, and audio endpoints on your account, so use a new key for every project.<br/>
        /// Example: 5f3c1b9e-8a41-4a0e-9d3e-2f6a1c7b9e10
        /// </param>
        /// <param name="name">
        /// Give your video a custom name for easy identification.<br/>
        /// Default Value: Text to Video - dateTime<br/>
        /// Example: My Text to Video video
        /// </param>
        /// <param name="endSeconds">
        /// Output duration in seconds. On Free, choose up to 10 seconds unless you've bought a qualifying credit pack or completed an Auto Reload. The selected model must also support the duration.<br/>
        /// * **`gemini-omni-1.2`**: any integer from 3 to 15<br/>
        /// * **`happywan`**: any integer from 2 to 45<br/>
        /// * **`kling-2.6`**: 5, 10<br/>
        /// * **`kling-3.0`**: any integer from 3 to 15<br/>
        /// * **`kling-4.0`**: any integer from 3 to 30<br/>
        /// * **`kling-4.5-preview`**: any integer from 3 to 45<br/>
        /// * **`ltx-2.5`**: any integer from 1 to 60<br/>
        /// * **`minimax-h3`**: any integer from 1 to 30<br/>
        /// * **`seedance-1.5`**: any integer from 4 to 12<br/>
        /// * **`seedance-2.0`**: any integer from 4 to 15<br/>
        /// * **`seedance-2.0-fast`**: any integer from 4 to 15<br/>
        /// * **`seedance-2.0-mini`**: any integer from 4 to 15<br/>
        /// * **`seedance-2.5`**: any integer from 4 to 30<br/>
        /// * **`veo3.1`**: 4, 6, 8, 16, 24, 32, 40, 48, 56<br/>
        /// * **`veo3.1-lite`**: 4, 6, 8, 16, 24, 32, 40, 48, 56<br/>
        /// * **`wan-2.2`**: 3, 4, 5, 6, 7, 8, 9, 10, 15<br/>
        /// * **`wan-3.0`**: any integer from 2 to 30<br/>
        /// Example: 5
        /// </param>
        /// <param name="aspectRatio">
        /// Determines the aspect ratio of the output video.<br/>
        /// * **`gemini-omni-1.2`**: Supports 16:9, 9:16.<br/>
        /// * **`happywan`**: Supports 16:9, 9:16, 1:1.<br/>
        /// * **`kling-2.6`**: Supports 9:16, 16:9, 1:1.<br/>
        /// * **`kling-3.0`**: Supports 9:16, 16:9, 1:1.<br/>
        /// * **`kling-4.0`**: Supports 9:16, 16:9, 1:1.<br/>
        /// * **`kling-4.5-preview`**: Supports 9:16, 16:9, 1:1.<br/>
        /// * **`ltx-2.5`**: Supports 9:16, 16:9, 1:1.<br/>
        /// * **`minimax-h3`**: Supports 16:9, 9:16, 1:1.<br/>
        /// * **`seedance-1.5`**: Supports 9:16, 16:9, 1:1.<br/>
        /// * **`seedance-2.0`**: Supports 9:16, 16:9, 1:1.<br/>
        /// * **`seedance-2.0-fast`**: Supports 9:16, 16:9, 1:1.<br/>
        /// * **`seedance-2.0-mini`**: Supports 9:16, 16:9, 1:1.<br/>
        /// * **`seedance-2.5`**: Supports 9:16, 16:9, 1:1.<br/>
        /// * **`veo3.1`**: Supports 9:16, 16:9.<br/>
        /// * **`veo3.1-lite`**: Supports 9:16, 16:9.<br/>
        /// * **`wan-2.2`**: Supports 9:16, 16:9, 1:1.<br/>
        /// * **`wan-3.0`**: Supports 16:9, 9:16, 1:1.<br/>
        /// Example: 16:9
        /// </param>
        /// <param name="resolution">
        /// If you omit the resolution and legacy quality settings, the API uses `720p` for models that support it and the lowest supported resolution for other models. On Free before a qualifying credit pack purchase or successful Auto Reload, the API uses `480p` instead. Estimates and `insufficient_credits` responses include the priced `model` and `resolution`. Send both in the create request to keep that price after buying credits.<br/>
        /// * **`gemini-omni-1.2`**: Supports 360p, 720p, 1080p, 4k.<br/>
        /// * **`happywan`**: Supports 480p, 720p, 1080p.<br/>
        /// * **`kling-2.6`**: Supports 720p, 1080p.<br/>
        /// * **`kling-3.0`**: Supports 720p, 1080p, 4k.<br/>
        /// * **`kling-4.0`**: Supports 720p, 1080p.<br/>
        /// * **`kling-4.5-preview`**: Supports 480p, 1080p.<br/>
        /// * **`ltx-2.5`**: Supports 480p, 720p, 1080p.<br/>
        /// * **`minimax-h3`**: Supports 480p, 720p, 1080p.<br/>
        /// * **`seedance-1.5`**: Supports 480p, 720p, 1080p.<br/>
        /// * **`seedance-2.0`**: Supports 480p, 720p, 1080p, 4k.<br/>
        /// * **`seedance-2.0-fast`**: Supports 480p, 720p.<br/>
        /// * **`seedance-2.0-mini`**: Supports 480p, 720p.<br/>
        /// * **`seedance-2.5`**: Supports 480p, 720p, 1080p, 4k.<br/>
        /// * **`veo3.1`**: Supports 720p, 1080p.<br/>
        /// * **`veo3.1-lite`**: Supports 720p, 1080p.<br/>
        /// * **`wan-2.2`**: Supports 480p, 720p, 1080p.<br/>
        /// * **`wan-3.0`**: Supports 480p, 720p, 1080p.<br/>
        /// Example: 480p
        /// </param>
        /// <param name="model">
        /// The AI model to use for video generation.<br/>
        /// * `default`: selects a model based on your account's model access, resolution, and duration. A qualifying credit pack purchase or a successful Auto Reload gives a Free account Creator-level model access.<br/>
        /// * `gemini-omni-1.2`: Best for precise clips up to 15s, references, and high-resolution output.<br/>
        /// * `happywan`: Clips up to 45 seconds with native audio and end-frame control.<br/>
        /// * `kling-2.6`: Best for action, motion blur, and controlled camera moves.<br/>
        /// * `kling-3.0`: Best for cinematic stories, references, and optional audio.<br/>
        /// * `kling-4.0`: Create cinematic videos with image and video references and optional audio.<br/>
        /// * `kling-4.5-preview`: Create videos up to 45 seconds with native dialogue, music, and sound effects.<br/>
        /// * `ltx-2.5`: Fastest for general scenes, long clips, audio, and rapid iteration.<br/>
        /// * `minimax-h3`: Great for reference-driven clips with native audio and longer durations.<br/>
        /// * `seedance-1.5`: Best for smooth, consistent motion with an end frame.<br/>
        /// * `seedance-2.0`: Best for reference-led clips with precise subject control.<br/>
        /// * `seedance-2.0-fast`: Fast reference-led clips with consistent motion and audio.<br/>
        /// * `seedance-2.0-mini`: Faster reference-led clips with consistent motion and audio.<br/>
        /// * `seedance-2.5`: Best for premium realism, detail, and natural motion.<br/>
        /// * `veo3.1`: Best for romantic interactions and expressive action, with realistic detail.<br/>
        /// * `veo3.1-lite`: Balanced realism and audio at a lower cost than Veo 3.1.<br/>
        /// * `wan-2.2`: Best for physical motion, action, and camera movement.<br/>
        /// * `wan-3.0`: High-quality video with native audio, long clips, and end-frame control.<br/>
        /// The legacy value `sora-2` runs `minimax-h3` and uses that model's limits and credit rates.<br/>
        /// If you specify the deprecated model value that includes the `-audio` suffix, this will be the same as included `audio` as `true`.<br/>
        /// Default Value: default<br/>
        /// Example: ltx-2.5
        /// </param>
        /// <param name="audio">
        /// Set to `true` to generate sound. For current model names, audio defaults to `false` even if `style.prompt` includes dialogue.<br/>
        /// Audio support varies by model:<br/>
        /// * **`gemini-omni-1.2`**: Toggle-able: no additional credits for audio<br/>
        /// * **`happywan`**: Toggle-able: no additional credits for audio<br/>
        /// * **`kling-2.6`**: Not supported<br/>
        /// * **`kling-3.0`**: Toggle-able: audio adds extra credits when enabled<br/>
        /// * **`kling-4.0`**: Toggle-able: no additional credits for audio<br/>
        /// * **`kling-4.5-preview`**: Toggle-able: no additional credits for audio<br/>
        /// * **`ltx-2.5`**: Toggle-able: no additional credits for audio<br/>
        /// * **`minimax-h3`**: Toggle-able: no additional credits for audio<br/>
        /// * **`seedance-1.5`**: Toggle-able: audio adds extra credits when enabled<br/>
        /// * **`seedance-2.0`**: Toggle-able: no additional credits for audio<br/>
        /// * **`seedance-2.0-fast`**: Toggle-able: no additional credits for audio<br/>
        /// * **`seedance-2.0-mini`**: Toggle-able: no additional credits for audio<br/>
        /// * **`seedance-2.5`**: Toggle-able: no additional credits for audio<br/>
        /// * **`veo3.1`**: Toggle-able: audio adds extra credits when enabled<br/>
        /// * **`veo3.1-lite`**: Toggle-able: audio adds extra credits when enabled<br/>
        /// * **`wan-2.2`**: Not supported<br/>
        /// * **`wan-3.0`**: Toggle-able: no additional credits for audio<br/>
        /// Example: true
        /// </param>
        /// <param name="style"></param>
        /// <param name="references">
        /// Name references without @ and refer to them as @name in style.prompt. Names must be unique, ignoring case. Maximum 50 references total. Omit for no references.<br/>
        /// Reference media for video generation. If you omit `model` or set it to `default`, the API selects a model that supports references.<br/>
        /// Supported models and reference media:<br/>
        /// * **`gemini-omni-1.2`**: Supports images, videos. Up to 10 references, including at most 3 videos.<br/>
        /// * **`happywan`**: Supports images, videos, audio. Up to 10 references, including at most 1 video. Audio references require an image or video reference.<br/>
        /// * **`kling-3.0`**: Supports images, videos. Up to 7 references, including at most 1 video. With a video reference, up to 4 images.<br/>
        /// * **`kling-4.0`**: Supports images, videos. Up to 10 references, including at most 1 video.<br/>
        /// * **`minimax-h3`**: Supports images, videos, audio. Up to 10 references, including at most 9 images, 3 videos, and 3 audio files. Audio references require an image or video reference. Video references must be 2–15 seconds each and 15 seconds combined, and are used in full. Audio references must be 2–15 seconds each and are used in full.<br/>
        /// * **`seedance-2.0`**: Supports images, videos, audio. Up to 10 references, including at most 3 videos and 3 audio files. Audio references require an image or video reference.<br/>
        /// * **`seedance-2.0-fast`**: Supports images, videos, audio. Up to 10 references, including at most 3 videos and 3 audio files. Audio references require an image or video reference.<br/>
        /// * **`seedance-2.0-mini`**: Supports images, videos, audio. Up to 10 references, including at most 3 videos and 3 audio files. Audio references require an image or video reference.<br/>
        /// * **`seedance-2.5`**: Supports images, videos, audio. Up to 50 references, including at most 30 images, 10 videos, and 10 audio files. Audio references require an image or video reference. The worker trims video references to 30 seconds combined and audio references to 30 seconds combined.<br/>
        /// * **`veo3.1`**: Supports images. Up to 3 references. Requires `end_seconds` of 8.<br/>
        /// * **`wan-3.0`**: Supports images, videos, audio. Up to 10 references, including at most 5 videos and 5 audio files. Audio references require an image or video reference.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::MagicHour.TextToVideoCreateVideoResponse> TextToVideoCreateVideoAsync(
            float endSeconds,
            global::MagicHour.TextToVideoCreateVideoRequestStyle style,
            string? idempotencyKey = default,
            string? name = default,
            global::MagicHour.TextToVideoCreateVideoRequestAspectRatio? aspectRatio = default,
            global::MagicHour.TextToVideoCreateVideoRequestResolution? resolution = default,
            global::MagicHour.TextToVideoCreateVideoRequestModel? model = default,
            bool? audio = default,
            global::System.Collections.Generic.IList<global::MagicHour.TextToVideoCreateVideoRequestReference>? references = default,
            global::MagicHour.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}