using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace OccaSoftware.MotionBlur.Runtime
{
	public class MotionBlurRendererFeature : ScriptableRendererFeature
	{
		[Serializable]
		public class Settings
		{
			public RenderPassEvent maskPassEvent;

			public RenderPassEvent blurPassEvent;
		}

		public Settings settings;

		private MotionBlurRenderPass motionBlurPass;

		private MotionBlurMaskRenderPass motionBlurMaskPass;

		private const string shaderName = "MotionBlurCompute";

		private ComputeShader shader;

		private bool warnedNoComputeSupport;

		private bool warnedXRUnsupported;

		private BetterMotionBlur motionBlur;

		public override void Create()
		{
		}

		private bool DeviceSupportsComputeShaders()
		{
			return false;
		}

		public bool LoadComputeShader()
		{
			return false;
		}

		internal bool RegisterMotionBlurStackComponent()
		{
			return false;
		}

		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
		}

		protected override void Dispose(bool disposing)
		{
		}

		private bool IsExcludedCameraType(CameraType type)
		{
			return false;
		}
	}
}
