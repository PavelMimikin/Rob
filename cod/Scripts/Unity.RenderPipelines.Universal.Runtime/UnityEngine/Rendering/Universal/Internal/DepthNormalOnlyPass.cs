using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering.RenderGraphModule;

namespace UnityEngine.Rendering.Universal.Internal
{
	public class DepthNormalOnlyPass : ScriptableRenderPass
	{
		private class PassData
		{
			internal bool enableRenderingLayers;

			internal RenderingLayerUtils.MaskSize maskSize;

			internal RendererListHandle rendererList;
		}

		private FilteringSettings m_FilteringSettings;

		private static readonly List<ShaderTagId> k_DepthNormals;

		private static readonly List<ShaderTagId> k_DepthNormalsOnly;

		internal static readonly string k_CameraNormalsTextureName;

		private static readonly int s_CameraDepthTextureID;

		private static readonly int s_CameraNormalsTextureID;

		private static readonly int s_CameraRenderingLayersTextureID;

		internal List<ShaderTagId> shaderTagIds { get; set; }

		internal bool enableRenderingLayers { get; set; }

		internal RenderingLayerUtils.MaskSize renderingLayersMaskSize { get; set; }

		[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
		public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
		{
		}

		[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
		}

		public DepthNormalOnlyPass(RenderPassEvent evt, RenderQueueRange renderQueueRange, LayerMask layerMask)
		{
		}

		public static GraphicsFormat GetGraphicsFormat()
		{
			return (GraphicsFormat)0;
		}

		public void Setup(RTHandle depthHandle, RTHandle normalHandle)
		{
		}

		public void Setup(RTHandle depthHandle, RTHandle normalHandle, RTHandle decalLayerHandle)
		{
		}

		private static void ExecutePass(RasterCommandBuffer cmd, PassData passData, RendererList rendererList)
		{
		}

		public override void OnCameraCleanup(CommandBuffer cmd)
		{
		}

		private RendererListParams InitRendererListParams(UniversalRenderingData renderingData, UniversalCameraData cameraData, UniversalLightData lightData)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(RendererListParams);
		}

		internal void Render(RenderGraph renderGraph, ContextContainer frameData, [In][IsReadOnly] ref TextureHandle cameraNormalsTexture, [In][IsReadOnly] ref TextureHandle depthTexture, [In][IsReadOnly] ref TextureHandle renderingLayersTexture, uint batchLayerMask, bool setGlobalDepth, bool setGlobalNormalAndRenderingLayers, bool allowPartialPass)
		{
		}
	}
}
