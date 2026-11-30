using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace OccaSoftware.MotionBlur.Runtime
{
	internal class MotionBlurRenderPass : ScriptableRenderPass
	{
		private class PassData
		{
			internal MotionBlurRenderPass renderPass;

			internal TextureHandle source;

			internal TextureHandle motionVector;

			internal TextureHandle mask;

			internal bool hasMask;

			internal RenderTextureDescriptor rtDescriptor;
		}

		private RTHandle motionBlurTarget;

		private readonly MotionBlurMaskRenderPass motionBlurMaskPass;

		private ComputeShader shader;

		private const string motionBlurTargetId = "_MotionBlurTarget";

		private const string profilerTag = "[Motion Blur] Render Pass";

		private const string cmdBufferName = "[Motion Blur] Command Buffer";

		private int targetKernel;

		private int groupsX;

		private int groupsY;

		private BetterMotionBlur motionBlur;

		public MotionBlurRenderPass(MotionBlurMaskRenderPass motionBlurMaskPass)
		{
		}

		public void Setup(BetterMotionBlur motionBlur)
		{
		}

		public void Dispose()
		{
		}

		public void SetShader(ComputeShader shader)
		{
		}

		private int GetGroupCount(int textureDimension, uint groupSize)
		{
			return 0;
		}

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
		}

		private void ExecutePass(PassData data, UnsafeGraphContext context)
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

		public void ExecutePass(CommandBuffer cmd, RTHandle source, Texture motionVector, RTHandle mask, RenderTextureDescriptor rtDescriptor)
		{
		}
	}
}
