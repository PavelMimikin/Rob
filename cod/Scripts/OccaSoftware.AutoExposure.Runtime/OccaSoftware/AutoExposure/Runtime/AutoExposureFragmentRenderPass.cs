using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace OccaSoftware.AutoExposure.Runtime
{
	internal sealed class AutoExposureFragmentRenderPass : ScriptableRenderPass
	{
		private class PassData
		{
			internal TextureHandle source;

			internal Camera camera;

			internal bool isSceneViewType;
		}

		private static class ShaderParams
		{
			public static int _SampleCount;

			public static int _Response;

			public static int _ClampingEnabled;

			public static int _ClampingBracket;

			public static int _AnimateSamplePositions;

			public static int _IsFirstFrame;

			public static int _MeteringMaskMode;

			public static int _MeteringMaskTexture;

			public static int _MeteringProceduralFalloff;

			public static int _AdaptationMode;

			public static int _FixedCompensation;

			public static int _DarkToLightSpeed;

			public static int _LightToDarkSpeed;

			public static int _EvMin;

			public static int _EvMax;

			public static int _ExposureCompensationCurve;
		}

		private const string profilerTag = "[Auto Exposure] Fragment Pass";

		private const string cmdBufferName = "AEPass";

		private RTHandle target;

		private RTHandle[] downscaledSource;

		private RTHandle perFrameDataRt;

		private Material calculateExposure;

		private Material applyExposure;

		private Material blitData;

		private Material blitScreen;

		private const string calculateExposurePath = "OccaSoftware/AutoExposure/FragmentCalculateExposure";

		private const string applyExposurePath = "OccaSoftware/AutoExposure/FragmentApply";

		private const string blitDataPath = "OccaSoftware/AutoExposure/FragmentBlitData";

		private const string blitScreenPath = "OccaSoftware/AutoExposure/BlitScreen";

		private const string sourceID = "_Source";

		private Dictionary<Camera, RenderTexture> cameraTextureMapping;

		private AutoExposureOverride autoExposure;

		private bool isFirst;

		private const string persistentDataId = "_AutoExposureDataPrevious";

		private const string outputId = "_AutoExposureResults";

		private const string perFrameDataId = "_AutoExposureData";

		private const string downscaleId = "_DownscaleResults";

		public void Setup(AutoExposureOverride autoExposure)
		{
		}

		private void SetupMaterials()
		{
		}

		private void GetShaderAndSetupMaterial(string path, ref Material material)
		{
		}

		private void ClearRenderTexture(RenderTexture renderTexture)
		{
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

		public void ConfigurePass(RenderTextureDescriptor cameraTextureDescriptor, Camera camera)
		{
		}

		[Obsolete]
		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
		}

		public void ExecutePass(CommandBuffer cmd, RTHandle source, Camera camera, bool isSceneViewCamera)
		{
		}

		private void WriteShaderParams(ref CommandBuffer cmd, bool isSceneView)
		{
		}

		public override void OnCameraCleanup(CommandBuffer cmd)
		{
		}

		internal void Dispose()
		{
		}
	}
}
