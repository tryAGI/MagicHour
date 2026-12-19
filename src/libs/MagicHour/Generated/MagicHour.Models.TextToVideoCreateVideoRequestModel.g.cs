
#nullable enable

namespace MagicHour
{
    /// <summary>
    /// The AI model to use for video generation.<br/>
    /// * `default`: selects a model based on your account's model access, resolution, and duration. A qualifying credit pack purchase or a successful Auto Reload gives a Free account Creator-level model access.<br/>
    /// * `gemini-omni-1.2`: Best for precise clips up to 15s, references, and high-resolution output.<br/>
    /// * `happywan`: Clips up to 45 seconds with native audio and end-frame control.<br/>
    /// * `kling-2.6`: Best for action, motion blur, and controlled camera moves.<br/>
    /// * `kling-3.0`: Best for cinematic stories, references, and optional audio.<br/>
    /// * `kling-4.0`: Create cinematic videos with image and video references and optional audio.<br/>
    /// * `kling-4.5-preview`: Create videos up to 45 seconds with native dialogue, music, and sound effects.<br/>
    /// * `ltx-2.5`: Fastest for general scenes, long clips, audio, and rapid iteration.<br/>
    /// * `minimax-h3`: Great for reference-driven clips with native audio and longer durations.<br/>
    /// * `seedance-1.5`: Best for smooth, consistent motion with an end frame.<br/>
    /// * `seedance-2.0`: Best for reference-led clips with precise subject control.<br/>
    /// * `seedance-2.0-fast`: Fast reference-led clips with consistent motion and audio.<br/>
    /// * `seedance-2.0-mini`: Faster reference-led clips with consistent motion and audio.<br/>
    /// * `seedance-2.5`: Best for premium realism, detail, and natural motion.<br/>
    /// * `veo3.1`: Best for romantic interactions and expressive action, with realistic detail.<br/>
    /// * `veo3.1-lite`: Balanced realism and audio at a lower cost than Veo 3.1.<br/>
    /// * `wan-2.2`: Best for physical motion, action, and camera movement.<br/>
    /// * `wan-3.0`: High-quality video with native audio, long clips, and end-frame control.<br/>
    /// The legacy value `sora-2` runs `minimax-h3` and uses that model's limits and credit rates.<br/>
    /// If you specify the deprecated model value that includes the `-audio` suffix, this will be the same as included `audio` as `true`.<br/>
    /// Default Value: default<br/>
    /// Example: ltx-2.5
    /// </summary>
    public enum TextToVideoCreateVideoRequestModel
    {
        /// <summary>
        /// selects a model based on your account's model access, resolution, and duration. A qualifying credit pack purchase or a successful Auto Reload gives a Free account Creator-level model access.
        /// </summary>
        Default,
        /// <summary>
        ///
        /// </summary>
        GeminiOmni11,
        /// <summary>
        /// Best for precise clips up to 15s, references, and high-resolution output.
        /// </summary>
        GeminiOmni12,
        /// <summary>
        /// Clips up to 45 seconds with native audio and end-frame control.
        /// </summary>
        Happywan,
        /// <summary>
        ///
        /// </summary>
        Kling16,
        /// <summary>
        ///
        /// </summary>
        Kling25,
        /// <summary>
        ///
        /// </summary>
        Kling25Audio,
        /// <summary>
        /// Best for action, motion blur, and controlled camera moves.
        /// </summary>
        Kling26,
        /// <summary>
        /// Best for cinematic stories, references, and optional audio.
        /// </summary>
        Kling30,
        /// <summary>
        /// Create cinematic videos with image and video references and optional audio.
        /// </summary>
        Kling40,
        /// <summary>
        /// Create videos up to 45 seconds with native dialogue, music, and sound effects.
        /// </summary>
        Kling45Preview,
        /// <summary>
        /// Fastest for general scenes, long clips, audio, and rapid iteration.
        /// </summary>
        Ltx2,
        /// <summary>
        ///
        /// </summary>
        Ltx23,
        /// <summary>
        /// Fastest for general scenes, long clips, audio, and rapid iteration.
        /// </summary>
        Ltx25,
        /// <summary>
        /// Great for reference-driven clips with native audio and longer durations.
        /// </summary>
        MinimaxH3,
        /// <summary>
        /// Best for smooth, consistent motion with an end frame.
        /// </summary>
        Seedance,
        /// <summary>
        /// Best for smooth, consistent motion with an end frame.
        /// </summary>
        Seedance15,
        /// <summary>
        /// Best for reference-led clips with precise subject control.
        /// </summary>
        Seedance20,
        /// <summary>
        /// Fast reference-led clips with consistent motion and audio.
        /// </summary>
        Seedance20Fast,
        /// <summary>
        /// Faster reference-led clips with consistent motion and audio.
        /// </summary>
        Seedance20Mini,
        /// <summary>
        /// Best for premium realism, detail, and natural motion.
        /// </summary>
        Seedance25,
        /// <summary>
        ///
        /// </summary>
        Sora2,
        /// <summary>
        /// Best for romantic interactions and expressive action, with realistic detail.
        /// </summary>
        Veo31,
        /// <summary>
        ///
        /// </summary>
        Veo31Audio,
        /// <summary>
        /// Balanced realism and audio at a lower cost than Veo 3.1.
        /// </summary>
        Veo31Lite,
        /// <summary>
        /// Best for physical motion, action, and camera movement.
        /// </summary>
        Wan22,
        /// <summary>
        /// High-quality video with native audio, long clips, and end-frame control.
        /// </summary>
        Wan30,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class TextToVideoCreateVideoRequestModelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this TextToVideoCreateVideoRequestModel value)
        {
            return value switch
            {
                TextToVideoCreateVideoRequestModel.Default => "default",
                TextToVideoCreateVideoRequestModel.GeminiOmni11 => "gemini-omni-1.1",
                TextToVideoCreateVideoRequestModel.GeminiOmni12 => "gemini-omni-1.2",
                TextToVideoCreateVideoRequestModel.Happywan => "happywan",
                TextToVideoCreateVideoRequestModel.Kling16 => "kling-1.6",
                TextToVideoCreateVideoRequestModel.Kling25 => "kling-2.5",
                TextToVideoCreateVideoRequestModel.Kling25Audio => "kling-2.5-audio",
                TextToVideoCreateVideoRequestModel.Kling26 => "kling-2.6",
                TextToVideoCreateVideoRequestModel.Kling30 => "kling-3.0",
                TextToVideoCreateVideoRequestModel.Kling40 => "kling-4.0",
                TextToVideoCreateVideoRequestModel.Kling45Preview => "kling-4.5-preview",
                TextToVideoCreateVideoRequestModel.Ltx2 => "ltx-2",
                TextToVideoCreateVideoRequestModel.Ltx23 => "ltx-2.3",
                TextToVideoCreateVideoRequestModel.Ltx25 => "ltx-2.5",
                TextToVideoCreateVideoRequestModel.MinimaxH3 => "minimax-h3",
                TextToVideoCreateVideoRequestModel.Seedance => "seedance",
                TextToVideoCreateVideoRequestModel.Seedance15 => "seedance-1.5",
                TextToVideoCreateVideoRequestModel.Seedance20 => "seedance-2.0",
                TextToVideoCreateVideoRequestModel.Seedance20Fast => "seedance-2.0-fast",
                TextToVideoCreateVideoRequestModel.Seedance20Mini => "seedance-2.0-mini",
                TextToVideoCreateVideoRequestModel.Seedance25 => "seedance-2.5",
                TextToVideoCreateVideoRequestModel.Sora2 => "sora-2",
                TextToVideoCreateVideoRequestModel.Veo31 => "veo3.1",
                TextToVideoCreateVideoRequestModel.Veo31Audio => "veo3.1-audio",
                TextToVideoCreateVideoRequestModel.Veo31Lite => "veo3.1-lite",
                TextToVideoCreateVideoRequestModel.Wan22 => "wan-2.2",
                TextToVideoCreateVideoRequestModel.Wan30 => "wan-3.0",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static TextToVideoCreateVideoRequestModel? ToEnum(string value)
        {
            return value switch
            {
                "default" => TextToVideoCreateVideoRequestModel.Default,
                "gemini-omni-1.1" => TextToVideoCreateVideoRequestModel.GeminiOmni11,
                "gemini-omni-1.2" => TextToVideoCreateVideoRequestModel.GeminiOmni12,
                "happywan" => TextToVideoCreateVideoRequestModel.Happywan,
                "kling-1.6" => TextToVideoCreateVideoRequestModel.Kling16,
                "kling-2.5" => TextToVideoCreateVideoRequestModel.Kling25,
                "kling-2.5-audio" => TextToVideoCreateVideoRequestModel.Kling25Audio,
                "kling-2.6" => TextToVideoCreateVideoRequestModel.Kling26,
                "kling-3.0" => TextToVideoCreateVideoRequestModel.Kling30,
                "kling-4.0" => TextToVideoCreateVideoRequestModel.Kling40,
                "kling-4.5-preview" => TextToVideoCreateVideoRequestModel.Kling45Preview,
                "ltx-2" => TextToVideoCreateVideoRequestModel.Ltx2,
                "ltx-2.3" => TextToVideoCreateVideoRequestModel.Ltx23,
                "ltx-2.5" => TextToVideoCreateVideoRequestModel.Ltx25,
                "minimax-h3" => TextToVideoCreateVideoRequestModel.MinimaxH3,
                "seedance" => TextToVideoCreateVideoRequestModel.Seedance,
                "seedance-1.5" => TextToVideoCreateVideoRequestModel.Seedance15,
                "seedance-2.0" => TextToVideoCreateVideoRequestModel.Seedance20,
                "seedance-2.0-fast" => TextToVideoCreateVideoRequestModel.Seedance20Fast,
                "seedance-2.0-mini" => TextToVideoCreateVideoRequestModel.Seedance20Mini,
                "seedance-2.5" => TextToVideoCreateVideoRequestModel.Seedance25,
                "sora-2" => TextToVideoCreateVideoRequestModel.Sora2,
                "veo3.1" => TextToVideoCreateVideoRequestModel.Veo31,
                "veo3.1-audio" => TextToVideoCreateVideoRequestModel.Veo31Audio,
                "veo3.1-lite" => TextToVideoCreateVideoRequestModel.Veo31Lite,
                "wan-2.2" => TextToVideoCreateVideoRequestModel.Wan22,
                "wan-3.0" => TextToVideoCreateVideoRequestModel.Wan30,
                _ => null,
            };
        }
    }
}