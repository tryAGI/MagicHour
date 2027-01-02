
#nullable enable

namespace MagicHour
{
    /// <summary>
    /// The AI model to use for image editing. Each model has different capabilities and costs.<br/>
    /// **Models:**<br/>
    /// - `default` - Use the model we recommend, which will change over time. This is recommended unless you need a specific model. This is the default behavior. Paid requests with more than 3 input images or a saved item use `nano-banana`.<br/>
    /// - `flux-2-klein` - from 5 credits/image<br/>
    ///   - Supported resolutions: 640px, 1k, 2k<br/>
    ///   - Available for tiers: free, creator, pro, business<br/>
    ///   - Max additional input images: 5<br/>
    /// - `flux-3-klein` - from 5 credits/image<br/>
    ///   - Supported resolutions: 640px, 1k, 2k<br/>
    ///   - Available for tiers: free, creator, pro, business<br/>
    ///   - Max additional input images: 1<br/>
    /// - `gpt-image-2` - from 50 credits/image<br/>
    ///   - Supported resolutions: 640px, 1k, 2k, 4k<br/>
    ///   - Available for tiers: creator, pro, business<br/>
    ///   - Max additional input images: 9<br/>
    /// - `gpt-image-2.5-flare` - from 100 credits/image<br/>
    ///   - Supported resolutions: 640px, 1k, 2k, 4k<br/>
    ///   - Available for tiers: creator, pro, business<br/>
    ///   - Max additional input images: 9<br/>
    /// - `gpt-image-2.6-sunburst` - from 100 credits/image<br/>
    ///   - Supported resolutions: 1k<br/>
    ///   - Available for tiers: creator, pro, business<br/>
    ///   - Max additional input images: 4<br/>
    /// - `krea-2` - from 10 credits/image<br/>
    ///   - Supported resolutions: 640px, 1k<br/>
    ///   - Available for tiers: free, creator, pro, business<br/>
    ///   - Max additional input images: 1<br/>
    /// - `mai-image-2.7` - from 75 credits/image<br/>
    ///   - Supported resolutions: 1k<br/>
    ///   - Available for tiers: creator, pro, business<br/>
    ///   - Max additional input images: 4<br/>
    /// - `mai-image-2.7-flash` - from 25 credits/image<br/>
    ///   - Supported resolutions: 1k<br/>
    ///   - Available for tiers: creator, pro, business<br/>
    ///   - Max additional input images: 4<br/>
    /// - `nano-banana` - from 50 credits/image<br/>
    ///   - Supported resolutions: 640px, 1k<br/>
    ///   - Available for tiers: creator, pro, business<br/>
    ///   - Max additional input images: 9<br/>
    /// - `nano-banana-2` - from 100 credits/image<br/>
    ///   - Supported resolutions: 640px, 1k, 2k, 4k<br/>
    ///   - Available for tiers: creator, pro, business<br/>
    ///   - Max additional input images: 9<br/>
    /// - `nano-banana-2-lite` - from 50 credits/image<br/>
    ///   - Supported resolutions: 640px, 1k<br/>
    ///   - Available for tiers: creator, pro, business<br/>
    ///   - Max additional input images: 9<br/>
    /// - `nano-banana-2.1` - from 50 credits/image<br/>
    ///   - Supported resolutions: 640px, 1k, 2k, 4k<br/>
    ///   - Available for tiers: creator, pro, business<br/>
    ///   - Max additional input images: 9<br/>
    /// - `nano-banana-3` - from 50 credits/image<br/>
    ///   - Supported resolutions: 640px, 1k, 2k, 4k<br/>
    ///   - Available for tiers: creator, pro, business<br/>
    ///   - Max additional input images: 9<br/>
    /// - `nano-banana-pro` - from 150 credits/image<br/>
    ///   - Supported resolutions: 1k, 2k, 4k<br/>
    ///   - Available for tiers: creator, pro, business<br/>
    ///   - Max additional input images: 9<br/>
    /// - `qwen-edit` - from 10 credits/image<br/>
    ///   - Supported resolutions: 640px, 1k, 2k<br/>
    ///   - Available for tiers: free, creator, pro, business<br/>
    ///   - Max additional input images: 2<br/>
    /// - `qwen-image-2.1` - from 10 credits/image<br/>
    ///   - Supported resolutions: 640px, 1k, 2k<br/>
    ///   - Available for tiers: free, creator, pro, business<br/>
    ///   - Max additional input images: 2<br/>
    /// - `seedream-v4` - from 40 credits/image<br/>
    ///   - Supported resolutions: 640px, 1k, 2k, 4k<br/>
    ///   - Available for tiers: creator, pro, business<br/>
    ///   - Max additional input images: 9<br/>
    /// - `seedream-v4.5` - from 50 credits/image<br/>
    ///   - Supported resolutions: 640px, 1k, 2k, 4k<br/>
    ///   - Available for tiers: creator, pro, business<br/>
    ///   - Max additional input images: 9<br/>
    /// - `seedream-v5-flash` - from 30 credits/image<br/>
    ///   - Supported resolutions: 640px, 1k, 2k<br/>
    ///   - Available for tiers: creator, pro, business<br/>
    ///   - Max additional input images: 9<br/>
    /// - `seedream-v5-pro` - from 75 credits/image<br/>
    ///   - Supported resolutions: 640px, 1k, 2k<br/>
    ///   - Available for tiers: creator, pro, business<br/>
    ///   - Max additional input images: 9<br/>
    /// Example: flux-2-klein
    /// </summary>
    public enum AiImageEditorCreateImageRequestModel
    {
        /// <summary>
        ///
        /// </summary>
        Default,
        /// <summary>
        ///
        /// </summary>
        Flux2Klein,
        /// <summary>
        ///
        /// </summary>
        Flux3Klein,
        /// <summary>
        ///
        /// </summary>
        GptImage2,
        /// <summary>
        ///
        /// </summary>
        GptImage25Flare,
        /// <summary>
        ///
        /// </summary>
        GptImage26Sunburst,
        /// <summary>
        ///
        /// </summary>
        Krea2,
        /// <summary>
        ///
        /// </summary>
        MaiImage27,
        /// <summary>
        ///
        /// </summary>
        MaiImage27Flash,
        /// <summary>
        ///
        /// </summary>
        NanoBanana,
        /// <summary>
        ///
        /// </summary>
        NanoBanana2,
        /// <summary>
        ///
        /// </summary>
        NanoBanana2Lite,
        /// <summary>
        ///
        /// </summary>
        NanoBanana21,
        /// <summary>
        ///
        /// </summary>
        NanoBanana3,
        /// <summary>
        ///
        /// </summary>
        NanoBananaPro,
        /// <summary>
        ///
        /// </summary>
        QwenEdit,
        /// <summary>
        ///
        /// </summary>
        QwenImage21,
        /// <summary>
        ///
        /// </summary>
        SeedreamV4,
        /// <summary>
        ///
        /// </summary>
        SeedreamV45,
        /// <summary>
        ///
        /// </summary>
        SeedreamV5Flash,
        /// <summary>
        ///
        /// </summary>
        SeedreamV5Pro,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AiImageEditorCreateImageRequestModelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AiImageEditorCreateImageRequestModel value)
        {
            return value switch
            {
                AiImageEditorCreateImageRequestModel.Default => "default",
                AiImageEditorCreateImageRequestModel.Flux2Klein => "flux-2-klein",
                AiImageEditorCreateImageRequestModel.Flux3Klein => "flux-3-klein",
                AiImageEditorCreateImageRequestModel.GptImage2 => "gpt-image-2",
                AiImageEditorCreateImageRequestModel.GptImage25Flare => "gpt-image-2.5-flare",
                AiImageEditorCreateImageRequestModel.GptImage26Sunburst => "gpt-image-2.6-sunburst",
                AiImageEditorCreateImageRequestModel.Krea2 => "krea-2",
                AiImageEditorCreateImageRequestModel.MaiImage27 => "mai-image-2.7",
                AiImageEditorCreateImageRequestModel.MaiImage27Flash => "mai-image-2.7-flash",
                AiImageEditorCreateImageRequestModel.NanoBanana => "nano-banana",
                AiImageEditorCreateImageRequestModel.NanoBanana2 => "nano-banana-2",
                AiImageEditorCreateImageRequestModel.NanoBanana2Lite => "nano-banana-2-lite",
                AiImageEditorCreateImageRequestModel.NanoBanana21 => "nano-banana-2.1",
                AiImageEditorCreateImageRequestModel.NanoBanana3 => "nano-banana-3",
                AiImageEditorCreateImageRequestModel.NanoBananaPro => "nano-banana-pro",
                AiImageEditorCreateImageRequestModel.QwenEdit => "qwen-edit",
                AiImageEditorCreateImageRequestModel.QwenImage21 => "qwen-image-2.1",
                AiImageEditorCreateImageRequestModel.SeedreamV4 => "seedream-v4",
                AiImageEditorCreateImageRequestModel.SeedreamV45 => "seedream-v4.5",
                AiImageEditorCreateImageRequestModel.SeedreamV5Flash => "seedream-v5-flash",
                AiImageEditorCreateImageRequestModel.SeedreamV5Pro => "seedream-v5-pro",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AiImageEditorCreateImageRequestModel? ToEnum(string value)
        {
            return value switch
            {
                "default" => AiImageEditorCreateImageRequestModel.Default,
                "flux-2-klein" => AiImageEditorCreateImageRequestModel.Flux2Klein,
                "flux-3-klein" => AiImageEditorCreateImageRequestModel.Flux3Klein,
                "gpt-image-2" => AiImageEditorCreateImageRequestModel.GptImage2,
                "gpt-image-2.5-flare" => AiImageEditorCreateImageRequestModel.GptImage25Flare,
                "gpt-image-2.6-sunburst" => AiImageEditorCreateImageRequestModel.GptImage26Sunburst,
                "krea-2" => AiImageEditorCreateImageRequestModel.Krea2,
                "mai-image-2.7" => AiImageEditorCreateImageRequestModel.MaiImage27,
                "mai-image-2.7-flash" => AiImageEditorCreateImageRequestModel.MaiImage27Flash,
                "nano-banana" => AiImageEditorCreateImageRequestModel.NanoBanana,
                "nano-banana-2" => AiImageEditorCreateImageRequestModel.NanoBanana2,
                "nano-banana-2-lite" => AiImageEditorCreateImageRequestModel.NanoBanana2Lite,
                "nano-banana-2.1" => AiImageEditorCreateImageRequestModel.NanoBanana21,
                "nano-banana-3" => AiImageEditorCreateImageRequestModel.NanoBanana3,
                "nano-banana-pro" => AiImageEditorCreateImageRequestModel.NanoBananaPro,
                "qwen-edit" => AiImageEditorCreateImageRequestModel.QwenEdit,
                "qwen-image-2.1" => AiImageEditorCreateImageRequestModel.QwenImage21,
                "seedream-v4" => AiImageEditorCreateImageRequestModel.SeedreamV4,
                "seedream-v4.5" => AiImageEditorCreateImageRequestModel.SeedreamV45,
                "seedream-v5-flash" => AiImageEditorCreateImageRequestModel.SeedreamV5Flash,
                "seedream-v5-pro" => AiImageEditorCreateImageRequestModel.SeedreamV5Pro,
                _ => null,
            };
        }
    }
}