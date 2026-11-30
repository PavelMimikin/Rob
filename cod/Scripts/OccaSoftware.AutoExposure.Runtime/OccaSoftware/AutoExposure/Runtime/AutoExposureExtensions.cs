using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace OccaSoftware.AutoExposure.Runtime
{
	internal static class AutoExposureExtensions
	{
		public class PassData
		{
			internal TextureHandle source;

			internal TextureHandle destination;

			internal int width;

			internal int height;

			internal bool isSceneViewType;

			internal bool isXRRendering;

			internal RTHandle aeHandle;

			internal uint threadGroupSizeX;

			internal uint threadGroupSizeY;

			internal Texture meteringMaskTexture;

			internal ComputeShader computeShader;

			internal int mainKernel;

			internal ComputeBuffer constDataBuffer;

			internal ComputeBuffer camBuffer;

			internal Texture2D compensationCurveParameter;

			internal int updateKernel;

			internal int rtKernel;

			internal AutoExposureAdaptationMode adaptationMode;

			internal float evMin;

			internal float evMax;

			internal float evCompensation;

			internal float darkToLightSpeed;

			internal float lightToDarkSpeed;

			internal bool isFirst;

			internal int meteringMaskMode;

			internal float meteringProceduralFalloff;
		}

		private static readonly AutoExposureComputeRenderPass.ConstantData[] _data;

		public static AutoExposureComputeRenderPass.ConstantData[] WrapInArray(AutoExposureComputeRenderPass.ConstantData value)
		{
			return null;
		}

		public static TextureHandle CreateDestinationTexture(RenderGraph renderGraph, UniversalResourceData resourceData)
		{
			return default(TextureHandle);
		}

		public static PassData GetPassData(PassData passData, UniversalResourceData resourceData, TextureHandle destination, RenderTextureDescriptor aeDescriptor, UniversalCameraData cameraData, RTHandle aeHandle, uint threadGroupSizeX, uint threadGroupSizeY, AutoExposureOverride autoExposure, ComputeShader computeShader, int mainKernel, ComputeBuffer constDataBuffer, ComputeBuffer camBuffer, int updateKernel, int rtKernel, bool isFirst)
		{
			return null;
		}

		public static void UseTextures(IUnsafeRenderGraphBuilder builder, TextureHandle source, TextureHandle destination)
		{
		}

		public static void SetRenderFunc(IUnsafeRenderGraphBuilder builder, UniversalResourceData resourceData, TextureHandle destination)
		{
		}

		private static void ExecutePass(PassData data, UnsafeGraphContext context)
		{
		}
	}
}
