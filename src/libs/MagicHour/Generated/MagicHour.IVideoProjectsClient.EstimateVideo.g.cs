#nullable enable

namespace MagicHour
{
    public partial interface IVideoProjectsClient
    {
        /// <summary>
        /// Estimate video credits<br/>
        /// Get the credits a video create request charges when it is submitted. Pass `tool` and `end_seconds`. For `ai-ugc-ad`, the estimate requires a specific `model` and `resolution` even when the create request can use defaults. For `audio-to-video` and `ai-video-upscaler`, `resolution` is required. Match the settings you plan to use for creation. For `image-to-video` and `text-to-video`, send the returned `model` and `resolution` in the create request to keep this price, because buying credits or changing plans can change the defaults. Tools billed per frame charge an estimate at submission, assuming 30 fps for an uploaded video, and settle to the frames that render. Does not create a project or spend credits. It prices the fields passed here. It does not check whether your plan allows the request, your balance or the rest of the create request.
        /// </summary>
        /// <param name="tool">
        /// Example: image-to-video
        /// </param>
        /// <param name="endSeconds">
        /// Example: 5
        /// </param>
        /// <param name="startSeconds"></param>
        /// <param name="model">
        /// Example: kling-3.0
        /// </param>
        /// <param name="resolution">
        /// Example: 720p
        /// </param>
        /// <param name="audio"></param>
        /// <param name="hasReferences"></param>
        /// <param name="mode"></param>
        /// <param name="hasVideoReference"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::MagicHour.ApiException"></exception>
        /// <remarks>
        /// curl --request GET \<br/>
        ///      --url 'https://api.magichour.ai/v1/estimate/video?tool=image-to-video&amp;end_seconds=5&amp;model=kling-3.0&amp;resolution=720p' \<br/>
        ///      --header 'accept: application/json' \<br/>
        ///      --header "authorization: Bearer $MAGIC_HOUR_API_KEY"
        /// </remarks>
        global::System.Threading.Tasks.Task<global::MagicHour.EstimateVideoResponse> EstimateVideoAsync(
            global::MagicHour.EstimateVideoTool tool,
            double endSeconds,
            double? startSeconds = default,
            string? model = default,
            string? resolution = default,
            bool? audio = default,
            bool? hasReferences = default,
            global::MagicHour.EstimateVideoMode? mode = default,
            bool? hasVideoReference = default,
            global::MagicHour.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Estimate video credits<br/>
        /// Get the credits a video create request charges when it is submitted. Pass `tool` and `end_seconds`. For `ai-ugc-ad`, the estimate requires a specific `model` and `resolution` even when the create request can use defaults. For `audio-to-video` and `ai-video-upscaler`, `resolution` is required. Match the settings you plan to use for creation. For `image-to-video` and `text-to-video`, send the returned `model` and `resolution` in the create request to keep this price, because buying credits or changing plans can change the defaults. Tools billed per frame charge an estimate at submission, assuming 30 fps for an uploaded video, and settle to the frames that render. Does not create a project or spend credits. It prices the fields passed here. It does not check whether your plan allows the request, your balance or the rest of the create request.
        /// </summary>
        /// <param name="tool">
        /// Example: image-to-video
        /// </param>
        /// <param name="endSeconds">
        /// Example: 5
        /// </param>
        /// <param name="startSeconds"></param>
        /// <param name="model">
        /// Example: kling-3.0
        /// </param>
        /// <param name="resolution">
        /// Example: 720p
        /// </param>
        /// <param name="audio"></param>
        /// <param name="hasReferences"></param>
        /// <param name="mode"></param>
        /// <param name="hasVideoReference"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::MagicHour.ApiException"></exception>
        /// <remarks>
        /// curl --request GET \<br/>
        ///      --url 'https://api.magichour.ai/v1/estimate/video?tool=image-to-video&amp;end_seconds=5&amp;model=kling-3.0&amp;resolution=720p' \<br/>
        ///      --header 'accept: application/json' \<br/>
        ///      --header "authorization: Bearer $MAGIC_HOUR_API_KEY"
        /// </remarks>
        global::System.Threading.Tasks.Task<global::MagicHour.AutoSDKHttpResponse<global::MagicHour.EstimateVideoResponse>> EstimateVideoAsResponseAsync(
            global::MagicHour.EstimateVideoTool tool,
            double endSeconds,
            double? startSeconds = default,
            string? model = default,
            string? resolution = default,
            bool? audio = default,
            bool? hasReferences = default,
            global::MagicHour.EstimateVideoMode? mode = default,
            bool? hasVideoReference = default,
            global::MagicHour.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}