#if EFFEKSEER_POSTPROCESSING_SUPPORT

using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

[Serializable]
[PostProcess(typeof(PostProcessingStackEffekseerRendererAfterStack), PostProcessEvent.AfterStack, "Effekseer/RenderingAfterStack")]
public sealed class PostProcessingStackEffekseerAfterStackSettings : PostProcessEffectSettings
{
	public override bool IsEnabledAndSupported(PostProcessRenderContext context)
	{
		return base.IsEnabledAndSupported(context) && Effekseer.EffekseerSettings.Instance.renderAsPostProcessingStack;
	}
}

#endif
