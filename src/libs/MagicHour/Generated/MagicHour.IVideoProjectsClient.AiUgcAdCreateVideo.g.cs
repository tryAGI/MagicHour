#nullable enable

namespace MagicHour
{
    public partial interface IVideoProjectsClient
    {
        /// <summary>
        /// AI UGC Ad Generator<br/>
        /// Create a spoken presenter or ad video from a prepared image, approved script and end_seconds. Supply the image in assets.image_file_path. Synthesized dialogue is included; separate speech generation and lip sync are unnecessary for the same operation. Reuse an approved image directly; use Image Editor only for a requested visual change or a source problem that prevents the shot. For a supplied portrait and an existing recording whose performance must be preserved, use AI Talking Photo instead. Costs credits and returns a project ID; poll GET /v1/video-projects/{id} for status and downloads. Read the parameter definitions for model, script, duration, resolution and plan constraints. Review presenter/product likeness, spoken claims and the complete final word; exact voice matching is not promised.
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
        ///      --url https://api.magichour.ai/v1/ai-ugc-ad \<br/>
        ///      --header 'accept: application/json' \<br/>
        ///      --header "authorization: Bearer $MAGIC_HOUR_API_KEY" \<br/>
        ///      --header 'content-type: application/json' \<br/>
        ///      --data '<br/>
        /// {<br/>
        ///   "assets": {<br/>
        ///     "image_file_path": "api-assets/id/image.jpg"<br/>
        ///   },<br/>
        ///   "script": "Meet your new everyday essential.",<br/>
        ///   "end_seconds": 4,<br/>
        ///   "model": "ltx-2.5",<br/>
        ///   "resolution": "480p"<br/>
        /// }<br/>
        /// '
        /// </remarks>
        global::System.Threading.Tasks.Task<global::MagicHour.AiUgcAdCreateVideoResponse> AiUgcAdCreateVideoAsync(

            global::MagicHour.AiUgcAdCreateVideoRequest request,
            string? idempotencyKey = default,
            global::MagicHour.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// AI UGC Ad Generator<br/>
        /// Create a spoken presenter or ad video from a prepared image, approved script and end_seconds. Supply the image in assets.image_file_path. Synthesized dialogue is included; separate speech generation and lip sync are unnecessary for the same operation. Reuse an approved image directly; use Image Editor only for a requested visual change or a source problem that prevents the shot. For a supplied portrait and an existing recording whose performance must be preserved, use AI Talking Photo instead. Costs credits and returns a project ID; poll GET /v1/video-projects/{id} for status and downloads. Read the parameter definitions for model, script, duration, resolution and plan constraints. Review presenter/product likeness, spoken claims and the complete final word; exact voice matching is not promised.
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
        ///      --url https://api.magichour.ai/v1/ai-ugc-ad \<br/>
        ///      --header 'accept: application/json' \<br/>
        ///      --header "authorization: Bearer $MAGIC_HOUR_API_KEY" \<br/>
        ///      --header 'content-type: application/json' \<br/>
        ///      --data '<br/>
        /// {<br/>
        ///   "assets": {<br/>
        ///     "image_file_path": "api-assets/id/image.jpg"<br/>
        ///   },<br/>
        ///   "script": "Meet your new everyday essential.",<br/>
        ///   "end_seconds": 4,<br/>
        ///   "model": "ltx-2.5",<br/>
        ///   "resolution": "480p"<br/>
        /// }<br/>
        /// '
        /// </remarks>
        global::System.Threading.Tasks.Task<global::MagicHour.AutoSDKHttpResponse<global::MagicHour.AiUgcAdCreateVideoResponse>> AiUgcAdCreateVideoAsResponseAsync(

            global::MagicHour.AiUgcAdCreateVideoRequest request,
            string? idempotencyKey = default,
            global::MagicHour.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// AI UGC Ad Generator<br/>
        /// Create a spoken presenter or ad video from a prepared image, approved script and end_seconds. Supply the image in assets.image_file_path. Synthesized dialogue is included; separate speech generation and lip sync are unnecessary for the same operation. Reuse an approved image directly; use Image Editor only for a requested visual change or a source problem that prevents the shot. For a supplied portrait and an existing recording whose performance must be preserved, use AI Talking Photo instead. Costs credits and returns a project ID; poll GET /v1/video-projects/{id} for status and downloads. Read the parameter definitions for model, script, duration, resolution and plan constraints. Review presenter/product likeness, spoken claims and the complete final word; exact voice matching is not promised.
        /// </summary>
        /// <param name="idempotencyKey">
        /// A unique string for this request, such as a UUID. Sending the same key again within 24 hours returns the original project instead of creating and charging for a new one. A key applies across all video, image, and audio endpoints on your account, so use a new key for every project.<br/>
        /// Example: 5f3c1b9e-8a41-4a0e-9d3e-2f6a1c7b9e10
        /// </param>
        /// <param name="assets"></param>
        /// <param name="script">
        /// The words the actor should speak. Character limits apply after trimming:<br/>
        /// * kling-3.0: 2304 characters.<br/>
        /// * ltx-2.5: 9804 characters.<br/>
        /// * veo3.1: 2500 characters.<br/>
        /// LTX and Kling dialogue wrappers count toward their model prompt limit.<br/>
        /// Example: Meet your new everyday essential.
        /// </param>
        /// <param name="endSeconds">
        /// Video duration in seconds. Supported values by model:<br/>
        /// * kling-3.0: 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 seconds.<br/>
        /// * ltx-2.5: 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 15, 20, 25, 30, 35, 40, 45, 50, 55, 60 seconds.<br/>
        /// * veo3.1: 4, 6, 8, 15, 22, 29, 36, 43, 50, 57, 64, 71, 78, 85, 92, 99, 106, 113, 120, 127, 134, 141 seconds.<br/>
        /// Free plans are limited to 5 seconds unless a credit pack has been purchased.<br/>
        /// Example: 4
        /// </param>
        /// <param name="model">
        /// Defaults to kling-3.0 with a paid plan, a qualifying credit pack purchase or a successful Auto Reload. Otherwise, the default is ltx-2.5.<br/>
        /// Example: ltx-2.5
        /// </param>
        /// <param name="resolution">
        /// Defaults to 720p with a paid plan, a qualifying credit pack purchase or a successful Auto Reload. Otherwise, the default is 480p. The API rejects resolutions unavailable for your model or account.<br/>
        /// Example: 480p
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::MagicHour.AiUgcAdCreateVideoResponse> AiUgcAdCreateVideoAsync(
            global::MagicHour.AiUgcAdCreateVideoRequestAssets assets,
            string script,
            double endSeconds,
            string? idempotencyKey = default,
            global::MagicHour.AiUgcAdCreateVideoRequestModel? model = default,
            global::MagicHour.AiUgcAdCreateVideoRequestResolution? resolution = default,
            global::MagicHour.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}