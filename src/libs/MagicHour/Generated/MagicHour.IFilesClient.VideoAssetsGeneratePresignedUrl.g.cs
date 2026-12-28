#nullable enable

namespace MagicHour
{
    public partial interface IFilesClient
    {
        /// <summary>
        /// Generate asset upload urls<br/>
        /// Generates a list of pre-signed upload URLs for the assets required. This API is only necessary if you want to upload to Magic Hour's storage. Refer to the [Input Files Guide](https://docs.magichour.ai/integration/inputs-and-outputs) for more details.<br/>
        /// The response array will match the order of items in the request body.<br/>
        /// **Valid file extensions per asset type**:<br/>
        /// - video: mp4, m4v, mov, webm<br/>
        /// - audio: mp3, wav, aac, flac, webm, weba, m4a, opus, ogg, oga, aiff, amr<br/>
        /// - image: png, jpg, jpeg, jpe, jfif, heic, heif, webp, avif, jp2, tiff, tif, bmp<br/>
        /// - gif: gif, webp, webm<br/>
        /// &gt; Note: `gif` is only supported for face swap API `video_file_path` field.<br/>
        /// To upload an MP4 with `PUT`, run this in Bash from the folder containing `video.mp4`. At the prompt, paste the full `upload_url` for that video, including its query string, without quotes. The URL authorizes the upload. Keep it private and omit your API key.<br/>
        /// ```bash<br/>
        /// (<br/>
        ///   IFS= read -rsp "Paste upload_url: " upload_url || exit 1<br/>
        ///   printf '\n' &gt;&amp;2<br/>
        ///   status=$(curl --disable --silent --show-error --globoff --proto '=https' \<br/>
        ///     --upload-file video.mp4 --output /dev/null --write-out '%{http_code}' \<br/>
        ///     --url "$upload_url") || exit 1<br/>
        ///   if [[ "$status" != 2?? ]]; then<br/>
        ///     echo "Upload failed (HTTP $status)" &gt;&amp;2<br/>
        ///     exit 1<br/>
        ///   fi<br/>
        ///   echo "Upload complete"<br/>
        /// )<br/>
        /// ```<br/>
        /// After the upload succeeds, use the `file_path` from the same response item as your project input.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::MagicHour.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///      --url https://api.magichour.ai/v1/files/upload-urls \<br/>
        ///      --header 'accept: application/json' \<br/>
        ///      --header "authorization: Bearer $MAGIC_HOUR_API_KEY" \<br/>
        ///      --header 'content-type: application/json' \<br/>
        ///      --data '<br/>
        /// {<br/>
        ///   "items": [<br/>
        ///     {<br/>
        ///       "type": "video",<br/>
        ///       "extension": "mp4"<br/>
        ///     },<br/>
        ///     {<br/>
        ///       "type": "audio",<br/>
        ///       "extension": "mp3"<br/>
        ///     }<br/>
        ///   ]<br/>
        /// }<br/>
        /// '
        /// </remarks>
        global::System.Threading.Tasks.Task<global::MagicHour.VideoAssetsGeneratePresignedUrlResponse> VideoAssetsGeneratePresignedUrlAsync(

            global::MagicHour.VideoAssetsGeneratePresignedUrlRequest request,
            global::MagicHour.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Generate asset upload urls<br/>
        /// Generates a list of pre-signed upload URLs for the assets required. This API is only necessary if you want to upload to Magic Hour's storage. Refer to the [Input Files Guide](https://docs.magichour.ai/integration/inputs-and-outputs) for more details.<br/>
        /// The response array will match the order of items in the request body.<br/>
        /// **Valid file extensions per asset type**:<br/>
        /// - video: mp4, m4v, mov, webm<br/>
        /// - audio: mp3, wav, aac, flac, webm, weba, m4a, opus, ogg, oga, aiff, amr<br/>
        /// - image: png, jpg, jpeg, jpe, jfif, heic, heif, webp, avif, jp2, tiff, tif, bmp<br/>
        /// - gif: gif, webp, webm<br/>
        /// &gt; Note: `gif` is only supported for face swap API `video_file_path` field.<br/>
        /// To upload an MP4 with `PUT`, run this in Bash from the folder containing `video.mp4`. At the prompt, paste the full `upload_url` for that video, including its query string, without quotes. The URL authorizes the upload. Keep it private and omit your API key.<br/>
        /// ```bash<br/>
        /// (<br/>
        ///   IFS= read -rsp "Paste upload_url: " upload_url || exit 1<br/>
        ///   printf '\n' &gt;&amp;2<br/>
        ///   status=$(curl --disable --silent --show-error --globoff --proto '=https' \<br/>
        ///     --upload-file video.mp4 --output /dev/null --write-out '%{http_code}' \<br/>
        ///     --url "$upload_url") || exit 1<br/>
        ///   if [[ "$status" != 2?? ]]; then<br/>
        ///     echo "Upload failed (HTTP $status)" &gt;&amp;2<br/>
        ///     exit 1<br/>
        ///   fi<br/>
        ///   echo "Upload complete"<br/>
        /// )<br/>
        /// ```<br/>
        /// After the upload succeeds, use the `file_path` from the same response item as your project input.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::MagicHour.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///      --url https://api.magichour.ai/v1/files/upload-urls \<br/>
        ///      --header 'accept: application/json' \<br/>
        ///      --header "authorization: Bearer $MAGIC_HOUR_API_KEY" \<br/>
        ///      --header 'content-type: application/json' \<br/>
        ///      --data '<br/>
        /// {<br/>
        ///   "items": [<br/>
        ///     {<br/>
        ///       "type": "video",<br/>
        ///       "extension": "mp4"<br/>
        ///     },<br/>
        ///     {<br/>
        ///       "type": "audio",<br/>
        ///       "extension": "mp3"<br/>
        ///     }<br/>
        ///   ]<br/>
        /// }<br/>
        /// '
        /// </remarks>
        global::System.Threading.Tasks.Task<global::MagicHour.AutoSDKHttpResponse<global::MagicHour.VideoAssetsGeneratePresignedUrlResponse>> VideoAssetsGeneratePresignedUrlAsResponseAsync(

            global::MagicHour.VideoAssetsGeneratePresignedUrlRequest request,
            global::MagicHour.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Generate asset upload urls<br/>
        /// Generates a list of pre-signed upload URLs for the assets required. This API is only necessary if you want to upload to Magic Hour's storage. Refer to the [Input Files Guide](https://docs.magichour.ai/integration/inputs-and-outputs) for more details.<br/>
        /// The response array will match the order of items in the request body.<br/>
        /// **Valid file extensions per asset type**:<br/>
        /// - video: mp4, m4v, mov, webm<br/>
        /// - audio: mp3, wav, aac, flac, webm, weba, m4a, opus, ogg, oga, aiff, amr<br/>
        /// - image: png, jpg, jpeg, jpe, jfif, heic, heif, webp, avif, jp2, tiff, tif, bmp<br/>
        /// - gif: gif, webp, webm<br/>
        /// &gt; Note: `gif` is only supported for face swap API `video_file_path` field.<br/>
        /// To upload an MP4 with `PUT`, run this in Bash from the folder containing `video.mp4`. At the prompt, paste the full `upload_url` for that video, including its query string, without quotes. The URL authorizes the upload. Keep it private and omit your API key.<br/>
        /// ```bash<br/>
        /// (<br/>
        ///   IFS= read -rsp "Paste upload_url: " upload_url || exit 1<br/>
        ///   printf '\n' &gt;&amp;2<br/>
        ///   status=$(curl --disable --silent --show-error --globoff --proto '=https' \<br/>
        ///     --upload-file video.mp4 --output /dev/null --write-out '%{http_code}' \<br/>
        ///     --url "$upload_url") || exit 1<br/>
        ///   if [[ "$status" != 2?? ]]; then<br/>
        ///     echo "Upload failed (HTTP $status)" &gt;&amp;2<br/>
        ///     exit 1<br/>
        ///   fi<br/>
        ///   echo "Upload complete"<br/>
        /// )<br/>
        /// ```<br/>
        /// After the upload succeeds, use the `file_path` from the same response item as your project input.
        /// </summary>
        /// <param name="items">
        /// The list of assets to upload. The response array will match the order of items in the request body.<br/>
        /// Example: [{"type":"video","extension":"mp4"}, {"type":"audio","extension":"mp3"}]
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::MagicHour.VideoAssetsGeneratePresignedUrlResponse> VideoAssetsGeneratePresignedUrlAsync(
            global::System.Collections.Generic.IList<global::MagicHour.VideoAssetsGeneratePresignedUrlRequestItem> items,
            global::MagicHour.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}