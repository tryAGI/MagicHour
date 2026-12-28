#nullable enable

namespace MagicHour
{
    public partial interface IImageProjectsClient
    {
        /// <summary>
        /// AI Face Editor<br/>
        /// Edit facial features in one image. Each request costs 1 credit, even when you adjust several settings. The maximum output resolution depends on your account access. A qualifying credit pack gives Basic accounts Creator-level limits. See [Magic Hour API Pricing](https://docs.magichour.ai/billing/overview) for credit and access details.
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
        ///      --url https://api.magichour.ai/v1/ai-face-editor \<br/>
        ///      --header 'accept: application/json' \<br/>
        ///      --header "authorization: Bearer $MAGIC_HOUR_API_KEY" \<br/>
        ///      --header 'content-type: application/json' \<br/>
        ///      --data '<br/>
        /// {<br/>
        ///   "name": "My Face Editor image",<br/>
        ///   "assets": {<br/>
        ///     "image_file_path": "api-assets/id/1234.png"<br/>
        ///   },<br/>
        ///   "style": {<br/>
        ///     "enhance_face": false,<br/>
        ///     "eyebrow_direction": 0,<br/>
        ///     "eye_gaze_horizontal": 0,<br/>
        ///     "eye_gaze_vertical": 0,<br/>
        ///     "eye_open_ratio": 0,<br/>
        ///     "lip_open_ratio": 0,<br/>
        ///     "head_roll": 0,<br/>
        ///     "mouth_grim": 0,<br/>
        ///     "mouth_pout": 0,<br/>
        ///     "mouth_purse": 0,<br/>
        ///     "mouth_smile": 0,<br/>
        ///     "mouth_position_horizontal": 0,<br/>
        ///     "mouth_position_vertical": 0,<br/>
        ///     "head_pitch": 0,<br/>
        ///     "head_yaw": 0<br/>
        ///   }<br/>
        /// }<br/>
        /// '
        /// </remarks>
        global::System.Threading.Tasks.Task<global::MagicHour.AiFaceEditorEditImageResponse> AiFaceEditorEditImageAsync(

            global::MagicHour.AiFaceEditorEditImageRequest request,
            string? idempotencyKey = default,
            global::MagicHour.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// AI Face Editor<br/>
        /// Edit facial features in one image. Each request costs 1 credit, even when you adjust several settings. The maximum output resolution depends on your account access. A qualifying credit pack gives Basic accounts Creator-level limits. See [Magic Hour API Pricing](https://docs.magichour.ai/billing/overview) for credit and access details.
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
        ///      --url https://api.magichour.ai/v1/ai-face-editor \<br/>
        ///      --header 'accept: application/json' \<br/>
        ///      --header "authorization: Bearer $MAGIC_HOUR_API_KEY" \<br/>
        ///      --header 'content-type: application/json' \<br/>
        ///      --data '<br/>
        /// {<br/>
        ///   "name": "My Face Editor image",<br/>
        ///   "assets": {<br/>
        ///     "image_file_path": "api-assets/id/1234.png"<br/>
        ///   },<br/>
        ///   "style": {<br/>
        ///     "enhance_face": false,<br/>
        ///     "eyebrow_direction": 0,<br/>
        ///     "eye_gaze_horizontal": 0,<br/>
        ///     "eye_gaze_vertical": 0,<br/>
        ///     "eye_open_ratio": 0,<br/>
        ///     "lip_open_ratio": 0,<br/>
        ///     "head_roll": 0,<br/>
        ///     "mouth_grim": 0,<br/>
        ///     "mouth_pout": 0,<br/>
        ///     "mouth_purse": 0,<br/>
        ///     "mouth_smile": 0,<br/>
        ///     "mouth_position_horizontal": 0,<br/>
        ///     "mouth_position_vertical": 0,<br/>
        ///     "head_pitch": 0,<br/>
        ///     "head_yaw": 0<br/>
        ///   }<br/>
        /// }<br/>
        /// '
        /// </remarks>
        global::System.Threading.Tasks.Task<global::MagicHour.AutoSDKHttpResponse<global::MagicHour.AiFaceEditorEditImageResponse>> AiFaceEditorEditImageAsResponseAsync(

            global::MagicHour.AiFaceEditorEditImageRequest request,
            string? idempotencyKey = default,
            global::MagicHour.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// AI Face Editor<br/>
        /// Edit facial features in one image. Each request costs 1 credit, even when you adjust several settings. The maximum output resolution depends on your account access. A qualifying credit pack gives Basic accounts Creator-level limits. See [Magic Hour API Pricing](https://docs.magichour.ai/billing/overview) for credit and access details.
        /// </summary>
        /// <param name="idempotencyKey">
        /// A unique string for this request, such as a UUID. Sending the same key again within 24 hours returns the original project instead of creating and charging for a new one. A key applies across all video, image, and audio endpoints on your account, so use a new key for every project.<br/>
        /// Example: 5f3c1b9e-8a41-4a0e-9d3e-2f6a1c7b9e10
        /// </param>
        /// <param name="name">
        /// Give your image a custom name for easy identification.<br/>
        /// Default Value: Face Editor - dateTime<br/>
        /// Example: My Face Editor image
        /// </param>
        /// <param name="assets">
        /// Provide the assets for face editor
        /// </param>
        /// <param name="style">
        /// Face editing parameters
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::MagicHour.AiFaceEditorEditImageResponse> AiFaceEditorEditImageAsync(
            global::MagicHour.AiFaceEditorEditImageRequestAssets assets,
            global::MagicHour.AiFaceEditorEditImageRequestStyle style,
            string? idempotencyKey = default,
            string? name = default,
            global::MagicHour.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}