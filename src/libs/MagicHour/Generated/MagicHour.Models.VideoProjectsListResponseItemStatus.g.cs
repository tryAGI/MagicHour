
#nullable enable

namespace MagicHour
{
    /// <summary>
    /// The status of the video. Use Get video details to follow one video.<br/>
    /// Example: complete
    /// </summary>
    public enum VideoProjectsListResponseItemStatus
    {
        /// <summary>
        ///
        /// </summary>
        Canceled,
        /// <summary>
        ///
        /// </summary>
        Complete,
        /// <summary>
        ///
        /// </summary>
        Draft,
        /// <summary>
        ///
        /// </summary>
        Error,
        /// <summary>
        ///
        /// </summary>
        Queued,
        /// <summary>
        ///
        /// </summary>
        Rendering,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class VideoProjectsListResponseItemStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this VideoProjectsListResponseItemStatus value)
        {
            return value switch
            {
                VideoProjectsListResponseItemStatus.Canceled => "canceled",
                VideoProjectsListResponseItemStatus.Complete => "complete",
                VideoProjectsListResponseItemStatus.Draft => "draft",
                VideoProjectsListResponseItemStatus.Error => "error",
                VideoProjectsListResponseItemStatus.Queued => "queued",
                VideoProjectsListResponseItemStatus.Rendering => "rendering",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static VideoProjectsListResponseItemStatus? ToEnum(string value)
        {
            return value switch
            {
                "canceled" => VideoProjectsListResponseItemStatus.Canceled,
                "complete" => VideoProjectsListResponseItemStatus.Complete,
                "draft" => VideoProjectsListResponseItemStatus.Draft,
                "error" => VideoProjectsListResponseItemStatus.Error,
                "queued" => VideoProjectsListResponseItemStatus.Queued,
                "rendering" => VideoProjectsListResponseItemStatus.Rendering,
                _ => null,
            };
        }
    }
}