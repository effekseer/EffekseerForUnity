using UnityEngine;
using UnityEngine.Rendering;

namespace Effekseer.Internal
{
	public static class EffekseerRenderCoordinator
	{
		public static void Render(IEffekseerRenderer renderer, EffekseerRenderFrameInput input)
		{
			var frame = renderer.PrepareFrame(input);
			if (frame == null || !frame.HasVisibleEffects || frame.CommandBuffer == null)
			{
				return;
			}

			var commandBuffer = new EffekseerCommandBuffer(frame.CommandBuffer);
			PreparePhaseTarget(input, frame, true);
			renderer.RecordPhase(frame, EffekseerRenderPhase.Back, commandBuffer);

			PreparePhaseTarget(input, frame, false);
			renderer.RecordPhase(frame, EffekseerRenderPhase.Front, commandBuffer);
			renderer.EndFrame(frame);
		}

		public static void RenderExternal(IEffekseerRenderer renderer, EffekseerRenderFrameInput input, IEffekseerCommandBuffer commandBuffer)
		{
			var frame = renderer.PrepareFrame(input);
			if (frame == null || !frame.HasVisibleEffects)
			{
				return;
			}

			renderer.RecordPhase(frame, EffekseerRenderPhase.Back, commandBuffer);
			renderer.RecordPhase(frame, EffekseerRenderPhase.Front, commandBuffer);
			renderer.EndFrame(frame);
		}

		static void PreparePhaseTarget(EffekseerRenderFrameInput input, EffekseerPreparedFrame frame, bool includeDepth)
		{
			var commandBuffer = frame.CommandBuffer;
			var target = input.RenderTargetProperty;
			var blitter = input.Blitter;

			if (target != null && input.SetDefaultRenderTarget)
			{
				target.SetDefaultRenderTarget(commandBuffer, blitter);
			}

			if (frame.Background != null)
			{
				if (target != null)
				{
					target.ApplyToCommandBuffer(commandBuffer, frame.Background, blitter);
				}
				else
				{
					blitter.Blit(commandBuffer, BuiltinRenderTextureType.CameraTarget, frame.Background.renderTexture, false);
					blitter.SetRenderTarget(commandBuffer, BuiltinRenderTextureType.CameraTarget, false);
				}
			}

			if (includeDepth && frame.Depth != null)
			{
				if (target != null)
				{
					target.ApplyToCommandBuffer(commandBuffer, frame.Depth, blitter);
				}
				else
				{
					blitter.Blit(commandBuffer, BuiltinRenderTextureType.Depth, frame.Depth.renderTexture, false);
					blitter.SetRenderTarget(commandBuffer, BuiltinRenderTextureType.CameraTarget, false);
				}
			}

			if (target != null && target.Viewport.HasValue)
			{
				commandBuffer.SetViewport(target.Viewport.Value);
			}
		}
	}
}
