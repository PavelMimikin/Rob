using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace WorldAO
{
	public class WorldAORenderGeometryRenderPass : ScriptableRenderPass, IDisposable
	{
		private class PassData
		{
			public Material Material;

			public Camera Camera;

			public RendererListHandle ObjectsToRender;

			public TextureHandle TopDownDepthRT;

			public TextureHandle TopDownDepthRT2;

			public TextureHandle TopDownDepthRT3;

			public TextureHandle BlurRT;

			public TextureHandle BlurRT2;

			public int TempTexturesWidth;

			public int TempTexturesHeight;

			public bool NeedToLimitOccluderHeight;

			public float LimitOccluderHeight;

			public bool NeedToDilate;

			public int DilationPassesCount;

			public bool NeedToBlur;

			public int BlurPassesCount;

			public bool DownSampling;
		}

		private static readonly ShaderTagId _shaderTagId;

		private const string _topDownDepthRTName = "_WorldAOTopDownDepth";

		private const string _topDownDepthRTName2 = "_WorldAOTopDownDepth2";

		private const string _topDownDepthRTName3 = "_WorldAOTopDownDepth3";

		private const string _blurRTName = "_WorldAOBlurRT";

		private const string _blurRTName2 = "_WorldAOBlurRT2";

		private readonly WorldAORendererFeature.Settings _settings;

		private readonly Material _material;

		private RTHandle _topDownDepthRT;

		private RTHandle _topDownDepthRT2;

		private RTHandle _topDownDepthRT3;

		private RTHandle _blurRT;

		private RTHandle _blurRT2;

		private RTHandle _resultRT;

		private WorldAOVolumeComponent _volumeComponent;

		private Camera _camera;

		public RTHandle GetTopDownDepthRT
		{
			get
			{
				return null;
			}
		}

		public WorldAORenderGeometryRenderPass(WorldAORendererFeature.Settings settings, Material material)
		{
		}

		public void SetupAdditionalData(WorldAOVolumeComponent volumeComponent)
		{
		}

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
		}

		private static void ExecutePass(PassData passData, UnsafeGraphContext context)
		{
		}

		public void ReleaseAllTexturesExceptResult()
		{
		}

		public void Dispose()
		{
		}

		private void EnsureCamera()
		{
		}

		private void SetupCameraSettings()
		{
		}
	}
}
