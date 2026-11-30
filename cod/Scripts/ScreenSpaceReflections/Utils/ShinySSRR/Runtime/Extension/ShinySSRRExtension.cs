using System.Collections.Generic;
using ShinySSRR;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace Utils.ShinySSRR.Runtime.Extension
{
	public static class ShinySSRRExtension
	{
		private static readonly int DoubleRenderersTexture;

		private static readonly int DoubleRenderersTextureRawDepthBuffer;

		private static readonly int DoubleRenderersDepthTexture;

		private static readonly int _ssrMetallicWorkflow;

		private static readonly List<ShaderTagId> ShaderTagIds;

		private static Material _copyDepthBufferMaterial;

		private static ProfilingSampler _profilingSamplerRenderDoubleRenderers;

		private static ProfilingSampler _profilingSamplerCopyDepthBuffer;

		private static FilteringSettings? _filteringSettings;

		public static ReflectionsWorkflow GetReflectionsWorkflow(ShinyScreenSpaceRaytracedReflections.ReflectionsWorkflowParameter parameter)
		{
			return ReflectionsWorkflow.SmoothnessOnly;
		}

		public static void EnableMetallicWorkflow(Material material, bool enable)
		{
		}

		public static void Setup()
		{
		}

		public static void CleanUp()
		{
		}

		public static RendererListHandle CreateDoubleRenderersRendererList(RenderGraph renderGraph, UniversalRenderingData renderingData, UniversalCameraData cameraData, UniversalLightData lightData)
		{
			return default(RendererListHandle);
		}

		public static void DrawDoubleRenderersReflection(CommandBuffer commandBuffer, RenderTextureDescriptor sourceDesc, RendererListHandle rendererListHandle)
		{
		}

		public static void SetDefaultSSRRayCastDataPacked(CommandBuffer cmd)
		{
		}

		public static void SetResultSSRRaycastDataPacked(CommandBuffer cmd, bool usingDeferredPass, bool isSmoothnessMetallicPassActive, int count, bool useReflectionsScripts)
		{
		}

		private static void CopyDepthBuffer(CommandBuffer commandBuffer, RenderTextureDescriptor desc)
		{
		}

		private static void FullScreenBlit(CommandBuffer commandBuffer, RenderTargetIdentifier destination, int pass)
		{
		}

		public static void FrameCleanUp(CommandBuffer commandBuffer)
		{
		}
	}
}
