#nullable enable

namespace MagicHour
{
    public partial interface IVideoProjectsClient
    {
        /// <summary>
        /// Lip Sync<br/>
        /// Match the lip movements in existing speaker footage to supplied replacement audio while retaining the source scene and performance. Supply assets.audio_file_path, assets.video_source, the matching video_file_path or youtube_url, and start_seconds/end_seconds. For a still portrait and recording, use AI Talking Photo. To translate the source speech while preserving the speaker's voice and synchronizing lips in one job, use AI Video Translator instead. Costs credits and returns a project ID; poll GET /v1/video-projects/{id} for status and downloads. Read the parameter definitions for generation-mode, source-video and plan constraints, then review mouth timing and complete speech in the result.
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
        ///      --url https://api.magichour.ai/v1/lip-sync \<br/>
        ///      --header 'accept: application/json' \<br/>
        ///      --header "authorization: Bearer $MAGIC_HOUR_API_KEY" \<br/>
        ///      --header 'content-type: application/json' \<br/>
        ///      --data '<br/>
        /// {<br/>
        ///   "name": "My Lip Sync video",<br/>
        ///   "resolution": "480p",<br/>
        ///   "start_seconds": 0,<br/>
        ///   "end_seconds": 5,<br/>
        ///   "max_fps_limit": 12,<br/>
        ///   "assets": {<br/>
        ///     "audio_file_path": "api-assets/id/1234.mp3",<br/>
        ///     "video_source": "file",<br/>
        ///     "video_file_path": "api-assets/id/1234.mp4"<br/>
        ///   },<br/>
        ///   "style": {<br/>
        ///     "generation_mode": "lite"<br/>
        ///   }<br/>
        /// }<br/>
        /// '
        /// </remarks>
        global::System.Threading.Tasks.Task<global::MagicHour.LipSyncCreateVideoResponse> LipSyncCreateVideoAsync(

            global::MagicHour.LipSyncCreateVideoRequest request,
            string? idempotencyKey = default,
            global::MagicHour.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Lip Sync<br/>
        /// Match the lip movements in existing speaker footage to supplied replacement audio while retaining the source scene and performance. Supply assets.audio_file_path, assets.video_source, the matching video_file_path or youtube_url, and start_seconds/end_seconds. For a still portrait and recording, use AI Talking Photo. To translate the source speech while preserving the speaker's voice and synchronizing lips in one job, use AI Video Translator instead. Costs credits and returns a project ID; poll GET /v1/video-projects/{id} for status and downloads. Read the parameter definitions for generation-mode, source-video and plan constraints, then review mouth timing and complete speech in the result.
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
        ///      --url https://api.magichour.ai/v1/lip-sync \<br/>
        ///      --header 'accept: application/json' \<br/>
        ///      --header "authorization: Bearer $MAGIC_HOUR_API_KEY" \<br/>
        ///      --header 'content-type: application/json' \<br/>
        ///      --data '<br/>
        /// {<br/>
        ///   "name": "My Lip Sync video",<br/>
        ///   "resolution": "480p",<br/>
        ///   "start_seconds": 0,<br/>
        ///   "end_seconds": 5,<br/>
        ///   "max_fps_limit": 12,<br/>
        ///   "assets": {<br/>
        ///     "audio_file_path": "api-assets/id/1234.mp3",<br/>
        ///     "video_source": "file",<br/>
        ///     "video_file_path": "api-assets/id/1234.mp4"<br/>
        ///   },<br/>
        ///   "style": {<br/>
        ///     "generation_mode": "lite"<br/>
        ///   }<br/>
        /// }<br/>
        /// '
        /// </remarks>
        global::System.Threading.Tasks.Task<global::MagicHour.AutoSDKHttpResponse<global::MagicHour.LipSyncCreateVideoResponse>> LipSyncCreateVideoAsResponseAsync(

            global::MagicHour.LipSyncCreateVideoRequest request,
            string? idempotencyKey = default,
            global::MagicHour.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Lip Sync<br/>
        /// Match the lip movements in existing speaker footage to supplied replacement audio while retaining the source scene and performance. Supply assets.audio_file_path, assets.video_source, the matching video_file_path or youtube_url, and start_seconds/end_seconds. For a still portrait and recording, use AI Talking Photo. To translate the source speech while preserving the speaker's voice and synchronizing lips in one job, use AI Video Translator instead. Costs credits and returns a project ID; poll GET /v1/video-projects/{id} for status and downloads. Read the parameter definitions for generation-mode, source-video and plan constraints, then review mouth timing and complete speech in the result.
        /// </summary>
        /// <param name="idempotencyKey">
        /// A unique string for this request, such as a UUID. Sending the same key again within 24 hours returns the original project instead of creating and charging for a new one. A key applies across all video, image, and audio endpoints on your account, so use a new key for every project.<br/>
        /// Example: 5f3c1b9e-8a41-4a0e-9d3e-2f6a1c7b9e10
        /// </param>
        /// <param name="name">
        /// Give your video a custom name for easy identification.<br/>
        /// Default Value: Lip Sync - dateTime<br/>
        /// Example: My Lip Sync video
        /// </param>
        /// <param name="resolution">
        /// Defaults to 480p. 720p and higher require a paid plan, a qualifying credit pack purchase or a successful Auto Reload. Each started second is billed at the selected resolution. The source video limits output resolution.<br/>
        /// Default Value: 480p<br/>
        /// Example: 480p
        /// </param>
        /// <param name="startSeconds">
        /// Start time of your clip (seconds). Must be ≥ 0.<br/>
        /// Example: 0
        /// </param>
        /// <param name="endSeconds">
        /// End time of your clip (seconds). Must be greater than start_seconds.<br/>
        /// Example: 5
        /// </param>
        /// <param name="maxFpsLimit">
        /// Caps the output frame rate. This does not change the price.<br/>
        /// Example: 12
        /// </param>
        /// <param name="assets">
        /// Provide the assets for lip-sync. For video, The `video_source` field determines whether `video_file_path` or `youtube_url` field is used<br/>
        /// Example: {"audio_file_path":"api-assets/id/1234.mp3","video_source":"file","video_file_path":"api-assets/id/1234.mp4"}
        /// </param>
        /// <param name="style">
        /// Attributes used to dictate the style of the output
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::MagicHour.LipSyncCreateVideoResponse> LipSyncCreateVideoAsync(
            float startSeconds,
            float endSeconds,
            global::MagicHour.LipSyncCreateVideoRequestAssets assets,
            string? idempotencyKey = default,
            string? name = default,
            global::MagicHour.LipSyncCreateVideoRequestResolution? resolution = default,
            double? maxFpsLimit = default,
            global::MagicHour.LipSyncCreateVideoRequestStyle? style = default,
            global::MagicHour.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}