
#nullable enable

namespace MagicHour
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class TextToVideoCreateVideoRequestStyle
    {
        /// <summary>
        /// Describe the scene. For dialogue or narration, choose a model that supports audio and set `"audio": true` at the top level. The model determines the character limit.<br/>
        /// * **`gemini-omni-1.2`**: 10000 characters.<br/>
        /// * **`happywan`**: 10000 characters.<br/>
        /// * **`kling-2.6`**: 2500 characters.<br/>
        /// * **`kling-3.0`**: 2500 characters.<br/>
        /// * **`kling-4.0`**: 10000 characters.<br/>
        /// * **`kling-4.5-preview`**: 16000 characters.<br/>
        /// * **`ltx-2.5`**: 10000 characters.<br/>
        /// * **`minimax-h3`**: 20000 characters.<br/>
        /// * **`seedance-1.5`**: 10000 characters.<br/>
        /// * **`seedance-2.0`**: 10000 characters.<br/>
        /// * **`seedance-2.0-fast`**: 10000 characters.<br/>
        /// * **`seedance-2.0-mini`**: 10000 characters.<br/>
        /// * **`seedance-2.5`**: 10000 characters.<br/>
        /// * **`veo3.1`**: 2500 characters.<br/>
        /// * **`veo3.1-lite`**: 2500 characters.<br/>
        /// * **`wan-2.2`**: 10000 characters.<br/>
        /// * **`wan-3.0`**: 10000 characters.<br/>
        /// For `default`, the limit of the automatically selected model applies. Selection depends on your account's model access, resolution, and duration. Specify an explicit model to use a known prompt limit. Prompts exceeding the effective model's limit are rejected, not truncated.<br/>
        /// Example: a dog running
        /// </summary>
        /// <example>a dog running</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Prompt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TextToVideoCreateVideoRequestStyle" /> class.
        /// </summary>
        /// <param name="prompt">
        /// Describe the scene. For dialogue or narration, choose a model that supports audio and set `"audio": true` at the top level. The model determines the character limit.<br/>
        /// * **`gemini-omni-1.2`**: 10000 characters.<br/>
        /// * **`happywan`**: 10000 characters.<br/>
        /// * **`kling-2.6`**: 2500 characters.<br/>
        /// * **`kling-3.0`**: 2500 characters.<br/>
        /// * **`kling-4.0`**: 10000 characters.<br/>
        /// * **`kling-4.5-preview`**: 16000 characters.<br/>
        /// * **`ltx-2.5`**: 10000 characters.<br/>
        /// * **`minimax-h3`**: 20000 characters.<br/>
        /// * **`seedance-1.5`**: 10000 characters.<br/>
        /// * **`seedance-2.0`**: 10000 characters.<br/>
        /// * **`seedance-2.0-fast`**: 10000 characters.<br/>
        /// * **`seedance-2.0-mini`**: 10000 characters.<br/>
        /// * **`seedance-2.5`**: 10000 characters.<br/>
        /// * **`veo3.1`**: 2500 characters.<br/>
        /// * **`veo3.1-lite`**: 2500 characters.<br/>
        /// * **`wan-2.2`**: 10000 characters.<br/>
        /// * **`wan-3.0`**: 10000 characters.<br/>
        /// For `default`, the limit of the automatically selected model applies. Selection depends on your account's model access, resolution, and duration. Specify an explicit model to use a known prompt limit. Prompts exceeding the effective model's limit are rejected, not truncated.<br/>
        /// Example: a dog running
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TextToVideoCreateVideoRequestStyle(
            string prompt)
        {
            this.Prompt = prompt ?? throw new global::System.ArgumentNullException(nameof(prompt));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TextToVideoCreateVideoRequestStyle" /> class.
        /// </summary>
        public TextToVideoCreateVideoRequestStyle()
        {
        }

    }
}