
#nullable enable

namespace MagicHour
{
    /// <summary>
    /// Defaults to 480p. 720p and higher require a paid plan, a qualifying credit pack purchase or a successful Auto Reload. Each started second is billed at the selected resolution. The source video limits output resolution.<br/>
    /// Default Value: 480p<br/>
    /// Example: 480p
    /// </summary>
    public enum LipSyncCreateVideoRequestResolution
    {
        /// <summary>
        ///
        /// </summary>
        x1080p,
        /// <summary>
        ///
        /// </summary>
        x480p,
        /// <summary>
        ///
        /// </summary>
        x4k,
        /// <summary>
        ///
        /// </summary>
        x720p,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class LipSyncCreateVideoRequestResolutionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this LipSyncCreateVideoRequestResolution value)
        {
            return value switch
            {
                LipSyncCreateVideoRequestResolution.x1080p => "1080p",
                LipSyncCreateVideoRequestResolution.x480p => "480p",
                LipSyncCreateVideoRequestResolution.x4k => "4k",
                LipSyncCreateVideoRequestResolution.x720p => "720p",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static LipSyncCreateVideoRequestResolution? ToEnum(string value)
        {
            return value switch
            {
                "1080p" => LipSyncCreateVideoRequestResolution.x1080p,
                "480p" => LipSyncCreateVideoRequestResolution.x480p,
                "4k" => LipSyncCreateVideoRequestResolution.x4k,
                "720p" => LipSyncCreateVideoRequestResolution.x720p,
                _ => null,
            };
        }
    }
}