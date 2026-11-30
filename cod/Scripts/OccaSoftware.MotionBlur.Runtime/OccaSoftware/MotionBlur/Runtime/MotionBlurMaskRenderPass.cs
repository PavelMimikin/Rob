using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace OccaSoftware.MotionBlur.Runtime
{
	internal class MotionBlurMaskRenderPass : ScriptableRenderPass
	{
		public class PassData
		{
			public RendererListHandle RendererListHandle;
		}

		private RTHandle motionBlurMask;

		private string motionBlurMaskTargetId;

		private BetterMotionBlur motionBlur;

		private const string profilerTag = "[Motion Blur] Mask Pass";

		private static readonly ShaderTagId[] shaderTagIds;

		private RenderStateBlock renderStateBlock;

		internal RTHandle MaskTexture
		{
			get
			{
				return null;
			}
		}

		internal TextureHandle RenderGraphMaskTexture { get; private set; }

		public void Setup(BetterMotionBlur motionBlur)
		{
		}

		public void Dispose()
		{
		}

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
		}

		[Obsolete]
		public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
		{
		}

		public RenderTextureDescriptor ConfigurePass(RenderTextureDescriptor cameraTextureDescriptor)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(RenderTextureDescriptor);
		}

		[Obsolete]
		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
		}

		public void ExecutePass(CommandBuffer cmd, RTHandle source)
		{
		}
	}
}
