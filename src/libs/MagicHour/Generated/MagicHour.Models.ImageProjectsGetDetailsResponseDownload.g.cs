
#nullable enable

namespace MagicHour
{
    /// <summary>
    /// The download url and expiration date of the image project
    /// </summary>
    public sealed partial class ImageProjectsGetDetailsResponseDownload
    {
        /// <summary>
        /// Example: https://d28dkohlqf5vwj.cloudfront.net/api-assets/playground/image-perfume.png
        /// </summary>
        /// <example>https://d28dkohlqf5vwj.cloudfront.net/api-assets/playground/image-perfume.png</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Url { get; set; }

        /// <summary>
        /// Example: 2099-01-01T00:00:00.000Z
        /// </summary>
        /// <example>2099-01-01T00:00:00.000Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("expires_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime ExpiresAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ImageProjectsGetDetailsResponseDownload" /> class.
        /// </summary>
        /// <param name="url">
        /// Example: https://d28dkohlqf5vwj.cloudfront.net/api-assets/playground/image-perfume.png
        /// </param>
        /// <param name="expiresAt">
        /// Example: 2099-01-01T00:00:00.000Z
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ImageProjectsGetDetailsResponseDownload(
            string url,
            global::System.DateTime expiresAt)
        {
            this.Url = url ?? throw new global::System.ArgumentNullException(nameof(url));
            this.ExpiresAt = expiresAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ImageProjectsGetDetailsResponseDownload" /> class.
        /// </summary>
        public ImageProjectsGetDetailsResponseDownload()
        {
        }

    }
}