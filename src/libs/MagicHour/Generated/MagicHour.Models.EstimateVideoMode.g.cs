
#nullable enable

namespace MagicHour
{
    /// <summary>
    ///
    /// </summary>
    public enum EstimateVideoMode
    {
        /// <summary>
        ///
        /// </summary>
        Animate,
        /// <summary>
        ///
        /// </summary>
        Replace,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class EstimateVideoModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EstimateVideoMode value)
        {
            return value switch
            {
                EstimateVideoMode.Animate => "animate",
                EstimateVideoMode.Replace => "replace",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EstimateVideoMode? ToEnum(string value)
        {
            return value switch
            {
                "animate" => EstimateVideoMode.Animate,
                "replace" => EstimateVideoMode.Replace,
                _ => null,
            };
        }
    }
}