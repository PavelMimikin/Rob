using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering.RenderGraphModule;

namespace UnityEngine.Rendering.Universal
{
	public static class RenderingUtils
	{
		private static List<ShaderTagId> m_LegacyShaderPassNames;

		private static AttachmentDescriptor s_EmptyAttachment;

		private static Mesh s_FullscreenMesh;

		private static Material s_ErrorMaterial;

		private static ShaderTagId[] s_ShaderTagValues;

		private static RenderStateBlock[] s_RenderStateBlocks;

		private static Dictionary<RenderTextureFormat, bool> m_RenderTextureFormatSupport;

		internal static AttachmentDescriptor emptyAttachment
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(AttachmentDescriptor);
			}
		}

		[Obsolete("Use Blitter.BlitCameraTexture instead of CommandBuffer.DrawMesh(fullscreenMesh, ...). #from(2022.2)")]
		public static Mesh fullscreenMesh
		{
			get
			{
				return null;
			}
		}

		internal static bool useStructuredBuffer
		{
			get
			{
				return false;
			}
		}

		private static Material errorMaterial
		{
			get
			{
				return null;
			}
		}

		internal static bool SupportsLightLayers(GraphicsDeviceType type)
		{
			return false;
		}

		public static void SetViewAndProjectionMatrices(CommandBuffer cmd, Matrix4x4 viewMatrix, Matrix4x4 projectionMatrix, bool setInverseMatrices)
		{
		}

		public static void SetViewAndProjectionMatrices(RasterCommandBuffer cmd, Matrix4x4 viewMatrix, Matrix4x4 projectionMatrix, bool setInverseMatrices)
		{
		}

		internal static void SetScaleBiasRt(RasterCommandBuffer cmd, [In][IsReadOnly] ref UniversalCameraData cameraData, RTHandle rTHandle)
		{
		}

		internal static void SetupOffscreenUIViewportParams(Material material, ref Rect pixelRect, bool isRenderToBackBufferTarget)
		{
		}

		internal static void Blit(CommandBuffer cmd, RTHandle source, Rect viewport, RTHandle destination, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction, ClearFlag clearFlag, Color clearColor, Material material, int passIndex = 0)
		{
		}

		internal static void Blit(CommandBuffer cmd, RTHandle source, Rect viewport, RTHandle destinationColor, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RTHandle destinationDepthStencil, RenderBufferLoadAction depthStencilLoadAction, RenderBufferStoreAction depthStencilStoreAction, ClearFlag clearFlag, Color clearColor, Material material, int passIndex = 0)
		{
		}

		internal static void FinalBlit(CommandBuffer cmd, UniversalCameraData cameraData, RTHandle source, RTHandle destination, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction, Material material, int passIndex)
		{
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		internal static void CreateRendererParamsObjectsWithError(ref CullingResults cullResults, Camera camera, FilteringSettings filterSettings, SortingCriteria sortFlags, ref RendererListParams param)
		{
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		internal static void CreateRendererListObjectsWithError(ScriptableRenderContext context, ref CullingResults cullResults, Camera camera, FilteringSettings filterSettings, SortingCriteria sortFlags, ref RendererList rl)
		{
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		internal static void CreateRendererListObjectsWithError(RenderGraph renderGraph, ref CullingResults cullResults, Camera camera, FilteringSettings filterSettings, SortingCriteria sortFlags, ref RendererListHandle rl)
		{
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		internal static void DrawRendererListObjectsWithError(RasterCommandBuffer cmd, ref RendererList rl)
		{
		}

		internal static void CreateRendererListWithRenderStateBlock(ScriptableRenderContext context, ref CullingResults cullResults, DrawingSettings ds, FilteringSettings fs, RenderStateBlock rsb, ref RendererList rl)
		{
		}

		internal static void CreateRendererListWithRenderStateBlock(RenderGraph renderGraph, ref CullingResults cullResults, DrawingSettings ds, FilteringSettings fs, RenderStateBlock rsb, ref RendererListHandle rl)
		{
		}

		internal static void ClearSystemInfoCache()
		{
		}

		public static bool SupportsRenderTextureFormat(RenderTextureFormat format)
		{
			return false;
		}

		[Obsolete("Use SystemInfo.IsFormatSupported instead. #from(2023.2)")]
		public static bool SupportsGraphicsFormat(GraphicsFormat format, FormatUsage usage)
		{
			return false;
		}

		internal static int GetLastValidColorBufferIndex(RenderTargetIdentifier[] colorBuffers)
		{
			return 0;
		}

		internal static uint GetValidColorBufferCount(RTHandle[] colorBuffers)
		{
			return 0u;
		}

		internal static bool IsMRT(RTHandle[] colorBuffers)
		{
			return false;
		}

		internal static bool Contains(RenderTargetIdentifier[] source, RenderTargetIdentifier value)
		{
			return false;
		}

		internal static int IndexOf(RTHandle[] source, RenderTargetIdentifier value)
		{
			return 0;
		}

		internal static int IndexOf(RTHandle[] source, RTHandle value)
		{
			return 0;
		}

		internal static uint CountDistinct(RTHandle[] source, RTHandle value)
		{
			return 0u;
		}

		internal static int LastValid(RTHandle[] source)
		{
			return 0;
		}

		internal static bool Contains(ClearFlag a, ClearFlag b)
		{
			return false;
		}

		internal static bool SequenceEqual(RTHandle[] left, RTHandle[] right)
		{
			return false;
		}

		internal static bool MultisampleDepthResolveSupported()
		{
			return false;
		}

		internal static bool RTHandleNeedsReAlloc(RTHandle handle, [In][IsReadOnly] ref TextureDesc descriptor, bool scaled)
		{
			return false;
		}

		internal static RenderTargetIdentifier GetCameraTargetIdentifier(ref RenderingData renderingData)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(RenderTargetIdentifier);
		}

		[Obsolete("This method will be removed in a future release. Please use ReAllocateHandleIfNeeded instead. #from(2023.3)")]
		public static bool ReAllocateIfNeeded(ref RTHandle handle, [In][IsReadOnly] ref RenderTextureDescriptor descriptor, FilterMode filterMode = (FilterMode)0, TextureWrapMode wrapMode = (TextureWrapMode)0, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, string name = "")
		{
			return false;
		}

		[Obsolete("This method will be removed in a future release. Please use ReAllocateHandleIfNeeded instead. #from(2023.3)")]
		public static bool ReAllocateIfNeeded(ref RTHandle handle, Vector2 scaleFactor, [In][IsReadOnly] ref RenderTextureDescriptor descriptor, FilterMode filterMode = (FilterMode)0, TextureWrapMode wrapMode = (TextureWrapMode)0, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, string name = "")
		{
			return false;
		}

		[Obsolete("This method will be removed in a future release. Please use ReAllocateHandleIfNeeded instead. #from(2023.3)")]
		public static bool ReAllocateIfNeeded(ref RTHandle handle, ScaleFunc scaleFunc, [In][IsReadOnly] ref RenderTextureDescriptor descriptor, FilterMode filterMode = (FilterMode)0, TextureWrapMode wrapMode = (TextureWrapMode)0, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, string name = "")
		{
			return false;
		}

		public static bool ReAllocateHandleIfNeeded(ref RTHandle handle, [In][IsReadOnly] ref RenderTextureDescriptor descriptor, FilterMode filterMode = (FilterMode)0, TextureWrapMode wrapMode = (TextureWrapMode)0, int anisoLevel = 1, float mipMapBias = 0f, string name = "")
		{
			return false;
		}

		public static bool ReAllocateHandleIfNeeded(ref RTHandle handle, TextureDesc descriptor, string name)
		{
			return false;
		}

		public static bool ReAllocateHandleIfNeeded(ref RTHandle handle, Vector2 scaleFactor, [In][IsReadOnly] ref RenderTextureDescriptor descriptor, FilterMode filterMode = (FilterMode)0, TextureWrapMode wrapMode = (TextureWrapMode)0, int anisoLevel = 1, float mipMapBias = 0f, string name = "")
		{
			return false;
		}

		public static bool ReAllocateHandleIfNeeded(ref RTHandle handle, ScaleFunc scaleFunc, [In][IsReadOnly] ref RenderTextureDescriptor descriptor, FilterMode filterMode = (FilterMode)0, TextureWrapMode wrapMode = (TextureWrapMode)0, int anisoLevel = 1, float mipMapBias = 0f, string name = "")
		{
			return false;
		}

		public static bool SetMaxRTHandlePoolCapacity(int capacity)
		{
			return false;
		}

		internal static void AddStaleResourceToPoolOrRelease(TextureDesc desc, RTHandle handle)
		{
		}

		public static DrawingSettings CreateDrawingSettings(ShaderTagId shaderTagId, ref RenderingData renderingData, SortingCriteria sortingCriteria)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(DrawingSettings);
		}

		public static DrawingSettings CreateDrawingSettings(ShaderTagId shaderTagId, UniversalRenderingData renderingData, UniversalCameraData cameraData, UniversalLightData lightData, SortingCriteria sortingCriteria)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(DrawingSettings);
		}

		public static DrawingSettings CreateDrawingSettings(List<ShaderTagId> shaderTagIdList, ref RenderingData renderingData, SortingCriteria sortingCriteria)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(DrawingSettings);
		}

		public static DrawingSettings CreateDrawingSettings(List<ShaderTagId> shaderTagIdList, UniversalRenderingData renderingData, UniversalCameraData cameraData, UniversalLightData lightData, SortingCriteria sortingCriteria)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(DrawingSettings);
		}

		internal static bool IsHandleYFlipped([In][IsReadOnly] ref RasterGraphContext renderGraphContext, [In][IsReadOnly] ref TextureHandle textureHandle)
		{
			return false;
		}

		internal static Vector4 GetFinalBlitScaleBias([In][IsReadOnly] ref RasterGraphContext renderGraphContext, [In][IsReadOnly] ref TextureHandle source, [In][IsReadOnly] ref TextureHandle destination)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector4);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static RTHandleAllocInfo CreateRTHandleAllocInfo([In][IsReadOnly] ref RenderTextureDescriptor descriptor, FilterMode filterMode, TextureWrapMode wrapMode, int anisoLevel, float mipMapBias, string name)
		{
			return default(RTHandleAllocInfo);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static RTHandleAllocInfo CreateRTHandleAllocInfo([In][IsReadOnly] ref TextureDesc descriptor, string name)
		{
			return default(RTHandleAllocInfo);
		}
	}
}
