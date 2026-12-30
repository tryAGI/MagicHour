
#nullable enable

namespace MagicHour
{
    /// <summary>
    /// Defaults to `gemini-omni-1.2` with a paid plan, a qualifying credit pack purchase or a successful Auto Reload. Otherwise, the default is `ltx-2.5`.<br/>
    /// * `gemini-omni-1.2`: Best for precise clips up to 15s, references, and high-resolution output. Requires Creator-level model access or higher.<br/>
    /// * `wan-3.0`: High-quality video with native audio, long clips, and end-frame control. Requires Creator-level model access or higher.<br/>
    /// * `happywan`: Clips up to 45 seconds with native audio and end-frame control. Requires Creator-level model access or higher.<br/>
    /// * `ltx-2.5`: Fastest for general scenes, long clips, audio, and rapid iteration.<br/>
    /// * `kling-4.0`: Create cinematic videos with image and video references and optional audio. Requires Creator-level model access or higher.<br/>
    /// Example: ltx-2.5
    /// </summary>
    public enum AiVideoEditorCreateVideoRequestModel
    {
        /// <summary>
        /// Best for precise clips up to 15s, references, and high-resolution output. Requires Creator-level model access or higher.
        /// </summary>
        GeminiOmni,
        /// <summary>
        ///
        /// </summary>
        GeminiOmni11,
        /// <summary>
        /// Best for precise clips up to 15s, references, and high-resolution output. Requires Creator-level model access or higher.
        /// </summary>
        GeminiOmni12,
        /// <summary>
        /// Clips up to 45 seconds with native audio and end-frame control. Requires Creator-level model access or higher.
        /// </summary>
        Happywan,
        /// <summary>
        /// Create cinematic videos with image and video references and optional audio. Requires Creator-level model access or higher.
        /// </summary>
        Kling40,
        /// <summary>
        ///
        /// </summary>
        Ltx23,
        /// <summary>
        /// Fastest for general scenes, long clips, audio, and rapid iteration.
        /// </summary>
        Ltx25,
        /// <summary>
        /// High-quality video with native audio, long clips, and end-frame control. Requires Creator-level model access or higher.
        /// </summary>
        Wan30,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AiVideoEditorCreateVideoRequestModelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AiVideoEditorCreateVideoRequestModel value)
        {
            return value switch
            {
                AiVideoEditorCreateVideoRequestModel.GeminiOmni => "gemini-omni",
                AiVideoEditorCreateVideoRequestModel.GeminiOmni11 => "gemini-omni-1.1",
                AiVideoEditorCreateVideoRequestModel.GeminiOmni12 => "gemini-omni-1.2",
                AiVideoEditorCreateVideoRequestModel.Happywan => "happywan",
                AiVideoEditorCreateVideoRequestModel.Kling40 => "kling-4.0",
                AiVideoEditorCreateVideoRequestModel.Ltx23 => "ltx-2.3",
                AiVideoEditorCreateVideoRequestModel.Ltx25 => "ltx-2.5",
                AiVideoEditorCreateVideoRequestModel.Wan30 => "wan-3.0",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AiVideoEditorCreateVideoRequestModel? ToEnum(string value)
        {
            return value switch
            {
                "gemini-omni" => AiVideoEditorCreateVideoRequestModel.GeminiOmni,
                "gemini-omni-1.1" => AiVideoEditorCreateVideoRequestModel.GeminiOmni11,
                "gemini-omni-1.2" => AiVideoEditorCreateVideoRequestModel.GeminiOmni12,
                "happywan" => AiVideoEditorCreateVideoRequestModel.Happywan,
                "kling-4.0" => AiVideoEditorCreateVideoRequestModel.Kling40,
                "ltx-2.3" => AiVideoEditorCreateVideoRequestModel.Ltx23,
                "ltx-2.5" => AiVideoEditorCreateVideoRequestModel.Ltx25,
                "wan-3.0" => AiVideoEditorCreateVideoRequestModel.Wan30,
                _ => null,
            };
        }
    }
}