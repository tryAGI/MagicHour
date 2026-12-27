
#nullable enable

namespace MagicHour
{
    /// <summary>
    /// 1k and 2k require a paid account. This setting overrides `max_resolution`.<br/>
    /// Example: 640px
    /// </summary>
    public enum HeadSwapCreateImageRequestResolution
    {
        /// <summary>
        ///
        /// </summary>
        x1k,
        /// <summary>
        ///
        /// </summary>
        x2k,
        /// <summary>
        ///
        /// </summary>
        x640px,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class HeadSwapCreateImageRequestResolutionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this HeadSwapCreateImageRequestResolution value)
        {
            return value switch
            {
                HeadSwapCreateImageRequestResolution.x1k => "1k",
                HeadSwapCreateImageRequestResolution.x2k => "2k",
                HeadSwapCreateImageRequestResolution.x640px => "640px",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static HeadSwapCreateImageRequestResolution? ToEnum(string value)
        {
            return value switch
            {
                "1k" => HeadSwapCreateImageRequestResolution.x1k,
                "2k" => HeadSwapCreateImageRequestResolution.x2k,
                "640px" => HeadSwapCreateImageRequestResolution.x640px,
                _ => null,
            };
        }
    }
}