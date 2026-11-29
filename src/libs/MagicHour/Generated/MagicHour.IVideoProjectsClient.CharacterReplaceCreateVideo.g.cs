#nullable enable

namespace MagicHour
{
    public partial interface IVideoProjectsClient
    {
        /// <summary>
        /// Character Replace<br/>
        /// Recast a subject in existing footage or transfer its motion onto a reference character. Supply assets.video_file_path, assets.image_file_path and the selected start_seconds/end_seconds interval. style.mode replace substitutes the subject in the source scene; animate transfers the performance onto the reference image's character and composition. For face-only identity changes that retain the source body and clothing, use Face Swap Video instead. Costs credits and returns a project ID; poll GET /v1/video-projects/{id} for status and downloads. Read the parameter definitions for model-dependent duration, resolution, prompt direction and subject-selection controls. Review the intended subject, character likeness, action timing and scene continuity.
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
        ///      --url https://api.magichour.ai/v1/character-replace \<br/>
        ///      --header 'accept: application/json' \<br/>
        ///      --header "authorization: Bearer $MAGIC_HOUR_API_KEY" \<br/>
        ///      --header 'content-type: application/json' \<br/>
        ///      --data '<br/>
        /// {<br/>
        ///   "name": "My Character Replace video",<br/>
        ///   "start_seconds": 0,<br/>
        ///   "end_seconds": 5,<br/>
        ///   "model": "wan-animate",<br/>
        ///   "resolution": "480p",<br/>
        ///   "assets": {<br/>
        ///     "video_file_path": "api-assets/id/1234.mp4",<br/>
        ///     "image_file_path": "api-assets/id/5678.png"<br/>
        ///   },<br/>
        ///   "style": {<br/>
        ///     "mode": "replace",<br/>
        ///     "selection_mode": "auto"<br/>
        ///   }<br/>
        /// }<br/>
        /// '
        /// </remarks>
        global::System.Threading.Tasks.Task<global::MagicHour.CharacterReplaceCreateVideoResponse> CharacterReplaceCreateVideoAsync(

            global::MagicHour.CharacterReplaceCreateVideoRequest request,
            string? idempotencyKey = default,
            global::MagicHour.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Character Replace<br/>
        /// Recast a subject in existing footage or transfer its motion onto a reference character. Supply assets.video_file_path, assets.image_file_path and the selected start_seconds/end_seconds interval. style.mode replace substitutes the subject in the source scene; animate transfers the performance onto the reference image's character and composition. For face-only identity changes that retain the source body and clothing, use Face Swap Video instead. Costs credits and returns a project ID; poll GET /v1/video-projects/{id} for status and downloads. Read the parameter definitions for model-dependent duration, resolution, prompt direction and subject-selection controls. Review the intended subject, character likeness, action timing and scene continuity.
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
        ///      --url https://api.magichour.ai/v1/character-replace \<br/>
        ///      --header 'accept: application/json' \<br/>
        ///      --header "authorization: Bearer $MAGIC_HOUR_API_KEY" \<br/>
        ///      --header 'content-type: application/json' \<br/>
        ///      --data '<br/>
        /// {<br/>
        ///   "name": "My Character Replace video",<br/>
        ///   "start_seconds": 0,<br/>
        ///   "end_seconds": 5,<br/>
        ///   "model": "wan-animate",<br/>
        ///   "resolution": "480p",<br/>
        ///   "assets": {<br/>
        ///     "video_file_path": "api-assets/id/1234.mp4",<br/>
        ///     "image_file_path": "api-assets/id/5678.png"<br/>
        ///   },<br/>
        ///   "style": {<br/>
        ///     "mode": "replace",<br/>
        ///     "selection_mode": "auto"<br/>
        ///   }<br/>
        /// }<br/>
        /// '
        /// </remarks>
        global::System.Threading.Tasks.Task<global::MagicHour.AutoSDKHttpResponse<global::MagicHour.CharacterReplaceCreateVideoResponse>> CharacterReplaceCreateVideoAsResponseAsync(

            global::MagicHour.CharacterReplaceCreateVideoRequest request,
            string? idempotencyKey = default,
            global::MagicHour.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Character Replace<br/>
        /// Recast a subject in existing footage or transfer its motion onto a reference character. Supply assets.video_file_path, assets.image_file_path and the selected start_seconds/end_seconds interval. style.mode replace substitutes the subject in the source scene; animate transfers the performance onto the reference image's character and composition. For face-only identity changes that retain the source body and clothing, use Face Swap Video instead. Costs credits and returns a project ID; poll GET /v1/video-projects/{id} for status and downloads. Read the parameter definitions for model-dependent duration, resolution, prompt direction and subject-selection controls. Review the intended subject, character likeness, action timing and scene continuity.
        /// </summary>
        /// <param name="idempotencyKey">
        /// A unique string for this request, such as a UUID. Sending the same key again within 24 hours returns the original project instead of creating and charging for a new one. A key applies across all video, image, and audio endpoints on your account, so use a new key for every project.<br/>
        /// Example: 5f3c1b9e-8a41-4a0e-9d3e-2f6a1c7b9e10
        /// </param>
        /// <param name="name">
        /// Give your video a custom name for easy identification.<br/>
        /// Default Value: Character Replace - dateTime<br/>
        /// Example: My Character Replace video
        /// </param>
        /// <param name="startSeconds">
        /// Start time of your clip (seconds). Must be ≥ 0.<br/>
        /// Default Value: 0<br/>
        /// Example: 0
        /// </param>
        /// <param name="endSeconds">
        /// End time of your clip (seconds). Must be greater than start_seconds.<br/>
        /// Example: 5
        /// </param>
        /// <param name="model">
        /// Model to use. Defaults to `wan-animate`.<br/>
        /// * **`wan-animate`**: 480p, 720p. Supports `points` subject selection.<br/>
        /// * **`kling-3.0`**: 720p, 1080p. Clips of 3–30 seconds in `animate` mode or 3–10 seconds in `replace` mode. Picks the main person automatically, so `points` are rejected.<br/>
        /// * **`kling-4.0`**: 720p, 1080p. Clips of 3–30 seconds in `replace` mode. Picks the main person automatically, so `points` are rejected.<br/>
        /// * **`minimax-h3`**: 480p, 720p, 1080p. Clips of 1–60 seconds in `animate` mode or 1–30 seconds in `replace` mode. Subject `points` are `replace`-only; `animate` with `selection_mode` `point` returns 422, and with `auto` or no `selection_mode` the points are ignored.<br/>
        /// Default Value: wan-animate<br/>
        /// Example: wan-animate
        /// </param>
        /// <param name="resolution">
        /// Output video resolution. Must be supported by `model`. Defaults to the lowest resolution available on your plan for that model.<br/>
        /// Example: 480p
        /// </param>
        /// <param name="assets">
        /// Source video and reference character image for the job.
        /// </param>
        /// <param name="style">
        /// Optional style controls for replace vs animate mode and subject selection.<br/>
        /// Example: {"mode":"replace","selection_mode":"auto"}
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::MagicHour.CharacterReplaceCreateVideoResponse> CharacterReplaceCreateVideoAsync(
            float endSeconds,
            global::MagicHour.CharacterReplaceCreateVideoRequestAssets assets,
            string? idempotencyKey = default,
            string? name = default,
            float? startSeconds = default,
            global::MagicHour.CharacterReplaceCreateVideoRequestModel? model = default,
            global::MagicHour.CharacterReplaceCreateVideoRequestResolution? resolution = default,
            global::MagicHour.CharacterReplaceCreateVideoRequestStyle? style = default,
            global::MagicHour.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}