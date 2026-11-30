using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace OccaSoftware.AutoExposure.Runtime
{
	internal sealed class AutoExposureComputeRenderPass : ScriptableRenderPass
	{
		private class PassData
		{
			internal TextureHandle source;

			internal RenderTextureDescriptor renderTextureDescriptor;

			internal Camera camera;

			internal bool isSceneViewType;

			internal bool isXRRendering;
		}

		public struct ConstantData
		{
			public float evMin;

			public float evMax;

			public float evCompensation;

			public int adaptationMode;

			public float darkToLightInterp;

			public float lightToDarkInterp;

			public float deltaTime;

			public uint screenSizeX;

			public uint screenSizeY;

			public int isFirstFrame;

			public int meteringMaskMode;

			public float meteringProceduralFalloff;

			public ConstantData(float evMin, float evMax, float evCompensation, int adaptationMode, float darkToLightInterp, float lightToDarkInterp, float deltaTime, uint screenSizeX, uint screenSizeY, int isFirstFrame, int meteringMaskMode, float meteringProceduralFalloff)
			{
				this.evMin = 0f;
				this.evMax = 0f;
				this.evCompensation = 0f;
				this.adaptationMode = 0;
				this.darkToLightInterp = 0f;
				this.lightToDarkInterp = 0f;
				this.deltaTime = 0f;
				this.screenSizeX = 0u;
				this.screenSizeY = 0u;
				this.isFirstFrame = 0;
				this.meteringMaskMode = 0;
				this.meteringProceduralFalloff = 0f;
			}
		}

		public static class ShaderParams
		{
			public static int MeteringMaskTexture;

			public static int Constants;

			public static int Data;

			public static int _AutoExposureTarget;

			public static int ExposureCompensationCurve;
		}

		private const string profilerTag = "[Auto Exposure] Compute Pass";

		private const string cmdBufferName = "AEPass";

		private const string shaderName = "os-AutoExposureCompute";

		private ComputeShader computeShader;

		private ComputeBuffer constDataBuffer;

		private int mainKernel;

		private int updateKernel;

		private int rtKernel;

		private bool isFirst;

		private uint threadGroupSizeX;

		private uint threadGroupSizeY;

		private RTHandle aeHandle;

		private const string handleId = "AutoExposureHandle";

		private Dictionary<Camera, ComputeBuffer> camBufferPairs;

		private AutoExposureOverride autoExposure;

		public void Setup(AutoExposureOverride autoExposure)
		{
		}

		public bool LoadComputeShader()
		{
			return false;
		}

		private void OnAssemblyReload()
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

		public RenderTextureDescriptor ConfigurePass(RenderTextureDescriptor cameraTextureDescriptor, Camera camera)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(RenderTextureDescriptor);
		}

		[Obsolete]
		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
		}

		public void ExecutePass(CommandBuffer cmd, RTHandle source, RenderTextureDescriptor cameraTextureDescriptor, Camera camera, bool isSceneViewCamera, bool isXRRendering)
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
