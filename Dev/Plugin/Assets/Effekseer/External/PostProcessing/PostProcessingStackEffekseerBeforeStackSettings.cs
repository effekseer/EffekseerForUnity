#if EFFEKSEER_POSTPROCESSING_SUPPORT

using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

[Serializable]
[PostProcess(typeof(PostProcessingStackEffekseerRendererBeforeStack), PostProcessEvent.BeforeStack, "Effekseer/RenderingBeforeStack")]
public sealed class PostProcessingStackEffekseerBeforeStackSettings : PostProcessEffectSettings
{
	public override bool IsEnabledAndSupported(PostProcessRenderContext context)
	{
		return base.IsEnabledAndSupported(context) && Effekseer.EffekseerSettings.Instance.renderAsPostProcessingStack;
	}
}

#endif
