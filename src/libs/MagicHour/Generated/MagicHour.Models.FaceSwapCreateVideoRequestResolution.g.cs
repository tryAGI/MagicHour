
#nullable enable

namespace MagicHour
{
    /// <summary>
    /// Defaults to 480p. 720p and higher require a paid plan, a qualifying credit pack purchase or a successful Auto Reload. Each started second is billed at the selected resolution. The source video limits output resolution.<br/>
    /// Default Value: 480p<br/>
    /// Example: 480p
    /// </summary>
    public enum FaceSwapCreateVideoRequestResolution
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
    public static class FaceSwapCreateVideoRequestResolutionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this FaceSwapCreateVideoRequestResolution value)
        {
            return value switch
            {
                FaceSwapCreateVideoRequestResolution.x1080p => "1080p",
                FaceSwapCreateVideoRequestResolution.x480p => "480p",
                FaceSwapCreateVideoRequestResolution.x4k => "4k",
                FaceSwapCreateVideoRequestResolution.x720p => "720p",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static FaceSwapCreateVideoRequestResolution? ToEnum(string value)
        {
            return value switch
            {
                "1080p" => FaceSwapCreateVideoRequestResolution.x1080p,
                "480p" => FaceSwapCreateVideoRequestResolution.x480p,
                "4k" => FaceSwapCreateVideoRequestResolution.x4k,
                "720p" => FaceSwapCreateVideoRequestResolution.x720p,
                _ => null,
            };
        }
    }
}