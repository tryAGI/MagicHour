
#nullable enable

namespace MagicHour
{
    /// <summary>
    /// Example: complete
    /// </summary>
    public enum VideoProjectsListStatus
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
    public static class VideoProjectsListStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this VideoProjectsListStatus value)
        {
            return value switch
            {
                VideoProjectsListStatus.Canceled => "canceled",
                VideoProjectsListStatus.Complete => "complete",
                VideoProjectsListStatus.Draft => "draft",
                VideoProjectsListStatus.Error => "error",
                VideoProjectsListStatus.Queued => "queued",
                VideoProjectsListStatus.Rendering => "rendering",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static VideoProjectsListStatus? ToEnum(string value)
        {
            return value switch
            {
                "canceled" => VideoProjectsListStatus.Canceled,
                "complete" => VideoProjectsListStatus.Complete,
                "draft" => VideoProjectsListStatus.Draft,
                "error" => VideoProjectsListStatus.Error,
                "queued" => VideoProjectsListStatus.Queued,
                "rendering" => VideoProjectsListStatus.Rendering,
                _ => null,
            };
        }
    }
}