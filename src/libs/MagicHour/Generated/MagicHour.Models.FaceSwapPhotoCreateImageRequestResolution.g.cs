
#nullable enable

namespace MagicHour
{
    /// <summary>
    /// 1k and higher require a paid account. Omit this field to keep the default resolution limit and flat rate.<br/>
    /// Example: 640px
    /// </summary>
    public enum FaceSwapPhotoCreateImageRequestResolution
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
        x4k,
        /// <summary>
        ///
        /// </summary>
        x640px,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class FaceSwapPhotoCreateImageRequestResolutionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this FaceSwapPhotoCreateImageRequestResolution value)
        {
            return value switch
            {
                FaceSwapPhotoCreateImageRequestResolution.x1k => "1k",
                FaceSwapPhotoCreateImageRequestResolution.x2k => "2k",
                FaceSwapPhotoCreateImageRequestResolution.x4k => "4k",
                FaceSwapPhotoCreateImageRequestResolution.x640px => "640px",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static FaceSwapPhotoCreateImageRequestResolution? ToEnum(string value)
        {
            return value switch
            {
                "1k" => FaceSwapPhotoCreateImageRequestResolution.x1k,
                "2k" => FaceSwapPhotoCreateImageRequestResolution.x2k,
                "4k" => FaceSwapPhotoCreateImageRequestResolution.x4k,
                "640px" => FaceSwapPhotoCreateImageRequestResolution.x640px,
                _ => null,
            };
        }
    }
}