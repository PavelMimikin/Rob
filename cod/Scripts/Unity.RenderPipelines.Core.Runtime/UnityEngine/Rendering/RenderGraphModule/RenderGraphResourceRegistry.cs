using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering.RendererUtils;

namespace UnityEngine.Rendering.RenderGraphModule
{
	internal class RenderGraphResourceRegistry
	{
		private delegate bool ResourceCreateCallback(InternalRenderGraphContext rgContext, IRenderGraphResource res);

		private delegate void ResourceCallback(InternalRenderGraphContext rgContext, IRenderGraphResource res);

		private class RenderGraphResourcesData
		{
			public DynamicArray<IRenderGraphResource> resourceArray;

			public int sharedResourcesCount;

			public IRenderGraphResourcePool pool;

			public ResourceCreateCallback createResourceCallback;

			public ResourceCallback releaseResourceCallback;

			public void Clear(bool onException, int frameIndex)
			{
			}

			public void Cleanup()
			{
			}

			public void PurgeUnusedGraphicsResources(int frameIndex)
			{
			}

			public int AddNewRenderGraphResource<ResType>(out ResType outRes, bool pooledResource = true) where ResType : IRenderGraphResource, new()
			{
				outRes = null;
				return 0;
			}
		}

		private const int kSharedResourceLifetime = 30;

		private static RenderGraphResourceRegistry m_CurrentRegistry;

		private RenderGraphResourcesData[] m_RenderGraphResources;

		private DynamicArray<RendererListResource> m_RendererListResources;

		private DynamicArray<RendererListLegacyResource> m_RendererListLegacyResources;

		private RenderGraphDebugParams m_RenderGraphDebug;

		private RenderGraphLogger m_ResourceLogger;

		private RenderGraphLogger m_FrameInformationLogger;

		private int m_CurrentFrameIndex;

		private int m_ExecutionCount;

		private RTHandle m_CurrentBackbuffer;

		private const int kInitialRendererListCount = 256;

		private List<RendererList> m_ActiveRendererLists;

		private static RenderTargetIdentifier emptyId;

		private static RenderTargetIdentifier builtinCameraRenderTarget;

		internal bool forceManualClearOfResource;

		internal static RenderGraphResourceRegistry current
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		private void CheckTextureResource(TextureResource texResource)
		{
		}

		internal RTHandle GetTexture([In][IsReadOnly] ref TextureHandle handle)
		{
			return null;
		}

		internal RTHandle GetTexture(int index)
		{
			return null;
		}

		internal bool TextureNeedsFallback([In][IsReadOnly] ref TextureHandle handle)
		{
			return false;
		}

		internal RendererList GetRendererList([In][IsReadOnly] ref RendererListHandle handle)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(RendererList);
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		private void CheckBufferResource(BufferResource bufferResource)
		{
		}

		internal GraphicsBuffer GetBuffer([In][IsReadOnly] ref BufferHandle handle)
		{
			return null;
		}

		internal GraphicsBuffer GetBuffer(int index)
		{
			return null;
		}

		internal RayTracingAccelerationStructure GetRayTracingAccelerationStructure([In][IsReadOnly] ref RayTracingAccelerationStructureHandle handle)
		{
			return null;
		}

		internal int GetSharedResourceCount(RenderGraphResourceType type)
		{
			return 0;
		}

		private RenderGraphResourceRegistry()
		{
		}

		internal RenderGraphResourceRegistry(RenderGraphDebugParams renderGraphDebug, RenderGraphLogger frameInformationLogger)
		{
		}

		internal void BeginRenderGraph(int executionCount)
		{
		}

		internal void BeginExecute(int currentFrameIndex)
		{
		}

		internal void EndExecute()
		{
		}

		internal void EnableIntraFrameMemoryAliasing(bool enabled)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		private void CheckHandleValidity([In][IsReadOnly] ref ResourceHandle res)
		{
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		private void CheckHandleValidity(RenderGraphResourceType type, int index)
		{
		}

		internal ResourceHandle IncrementWriteCount([In][IsReadOnly] ref ResourceHandle res)
		{
			return default(ResourceHandle);
		}

		internal void IncrementReadCount([In][IsReadOnly] ref ResourceHandle res)
		{
		}

		internal ResourceHandle GetLatestVersionHandle([In][IsReadOnly] ref ResourceHandle res)
		{
			return default(ResourceHandle);
		}

		internal ResourceHandle GetZeroVersionHandle([In][IsReadOnly] ref ResourceHandle res)
		{
			return default(ResourceHandle);
		}

		internal IRenderGraphResource GetResourceLowLevel([In][IsReadOnly] ref ResourceHandle res)
		{
			return null;
		}

		internal string GetRenderGraphResourceName([In][IsReadOnly] ref ResourceHandle res)
		{
			return null;
		}

		internal string GetRenderGraphResourceName(RenderGraphResourceType type, int index)
		{
			return null;
		}

		internal bool IsRenderGraphResourceImported([In][IsReadOnly] ref ResourceHandle res)
		{
			return false;
		}

		internal bool IsRenderGraphResourceShared(RenderGraphResourceType type, int index)
		{
			return false;
		}

		internal bool IsRenderGraphResourceShared([In][IsReadOnly] ref ResourceHandle res)
		{
			return false;
		}

		internal bool IsGraphicsResourceCreated([In][IsReadOnly] ref ResourceHandle res)
		{
			return false;
		}

		internal bool IsRendererListCreated([In][IsReadOnly] ref RendererListHandle res)
		{
			return false;
		}

		internal bool IsRenderGraphResourceImported(RenderGraphResourceType type, int index)
		{
			return false;
		}

		internal int GetRenderGraphResourceTransientIndex([In][IsReadOnly] ref ResourceHandle res)
		{
			return 0;
		}

		internal TextureHandle ImportTexture([In][IsReadOnly] ref RTHandle rt, bool isBuiltin = false)
		{
			return default(TextureHandle);
		}

		internal TextureHandle ImportTexture([In][IsReadOnly] ref RTHandle rt, [In][IsReadOnly] ref ImportResourceParams importParams, bool isBuiltin = false)
		{
			return default(TextureHandle);
		}

		internal TextureHandle ImportTexture([In][IsReadOnly] ref RTHandle rt, RenderTargetInfo info, [In][IsReadOnly] ref ImportResourceParams importParams)
		{
			return default(TextureHandle);
		}

		internal TextureHandle CreateSharedTexture([In][IsReadOnly] ref TextureDesc desc, bool explicitRelease)
		{
			return default(TextureHandle);
		}

		internal void RefreshSharedTextureDesc([In][IsReadOnly] ref TextureHandle texture, [In][IsReadOnly] ref TextureDesc desc)
		{
		}

		internal void ReleaseSharedTexture([In][IsReadOnly] ref TextureHandle texture)
		{
		}

		internal TextureHandle ImportBackbuffer(RenderTargetIdentifier rt, [In][IsReadOnly] ref RenderTargetInfo info, [In][IsReadOnly] ref ImportResourceParams importParams)
		{
			return default(TextureHandle);
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		private void ValidateRenderTarget([In][IsReadOnly] ref ResourceHandle res)
		{
		}

		internal void GetRenderTargetInfo([In][IsReadOnly] ref ResourceHandle res, out RenderTargetInfo outInfo)
		{
			outInfo = default(RenderTargetInfo);
		}

		internal GraphicsFormat GetFormat(GraphicsFormat color, GraphicsFormat depthStencil)
		{
			return (GraphicsFormat)0;
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		internal void ValidateFormat(GraphicsFormat color, GraphicsFormat depthStencil)
		{
		}

		internal TextureHandle CreateTexture([In][IsReadOnly] ref TextureDesc desc, int transientPassIndex = -1)
		{
			return default(TextureHandle);
		}

		internal void SetTextureAsMemoryLess([In][IsReadOnly] ref ResourceHandle handle)
		{
		}

		internal int GetResourceCount(RenderGraphResourceType type)
		{
			return 0;
		}

		internal int GetTextureResourceCount()
		{
			return 0;
		}

		internal TextureResource GetTextureResource([In][IsReadOnly] ref ResourceHandle handle)
		{
			return null;
		}

		internal TextureResource GetTextureResource(int index)
		{
			return null;
		}

		internal ref TextureDesc GetTextureResourceDesc([In][IsReadOnly] ref ResourceHandle handle, bool noThrowOnInvalidDesc = false)
		{
			throw null;
		}

		internal RendererListHandle CreateRendererList([In][IsReadOnly] ref RendererListDesc desc)
		{
			return default(RendererListHandle);
		}

		internal RendererListHandle CreateRendererList([In][IsReadOnly] ref RendererListParams desc)
		{
			return default(RendererListHandle);
		}

		internal RendererListHandle CreateShadowRendererList(ScriptableRenderContext context, ref ShadowDrawingSettings shadowDrawinSettings)
		{
			return default(RendererListHandle);
		}

		internal RendererListHandle CreateGizmoRendererList(ScriptableRenderContext context, [In][IsReadOnly] ref Camera camera, [In][IsReadOnly] ref GizmoSubset gizmoSubset)
		{
			return default(RendererListHandle);
		}

		internal RendererListHandle CreateUIOverlayRendererList(ScriptableRenderContext context, [In][IsReadOnly] ref Camera camera, [In][IsReadOnly] ref UISubset uiSubset)
		{
			return default(RendererListHandle);
		}

		internal RendererListHandle CreateWireOverlayRendererList(ScriptableRenderContext context, [In][IsReadOnly] ref Camera camera)
		{
			return default(RendererListHandle);
		}

		internal RendererListHandle CreateSkyboxRendererList(ScriptableRenderContext context, [In][IsReadOnly] ref Camera camera)
		{
			return default(RendererListHandle);
		}

		internal RendererListHandle CreateSkyboxRendererList(ScriptableRenderContext context, [In][IsReadOnly] ref Camera camera, Matrix4x4 projectionMatrix, Matrix4x4 viewMatrix)
		{
			return default(RendererListHandle);
		}

		internal RendererListHandle CreateSkyboxRendererList(ScriptableRenderContext context, [In][IsReadOnly] ref Camera camera, Matrix4x4 projectionMatrixL, Matrix4x4 viewMatrixL, Matrix4x4 projectionMatrixR, Matrix4x4 viewMatrixR)
		{
			return default(RendererListHandle);
		}

		internal BufferHandle ImportBuffer(GraphicsBuffer graphicsBuffer)
		{
			return default(BufferHandle);
		}

		internal BufferHandle CreateBuffer([In][IsReadOnly] ref BufferDesc desc, int transientPassIndex = -1)
		{
			return default(BufferHandle);
		}

		internal ref BufferDesc GetBufferResourceDesc([In][IsReadOnly] ref ResourceHandle handle, bool noThrowOnInvalidDesc = false)
		{
			throw null;
		}

		internal int GetBufferResourceCount()
		{
			return 0;
		}

		private BufferResource GetBufferResource([In][IsReadOnly] ref ResourceHandle handle)
		{
			return null;
		}

		private BufferResource GetBufferResource(int index)
		{
			return null;
		}

		private RayTracingAccelerationStructureResource GetRayTracingAccelerationStructureResource([In][IsReadOnly] ref ResourceHandle handle)
		{
			return null;
		}

		internal int GetRayTracingAccelerationStructureResourceCount()
		{
			return 0;
		}

		internal RayTracingAccelerationStructureHandle ImportRayTracingAccelerationStructure([In][IsReadOnly] ref RayTracingAccelerationStructure accelStruct, string name)
		{
			return default(RayTracingAccelerationStructureHandle);
		}

		internal void UpdateSharedResourceLastFrameIndex(int type, int index)
		{
		}

		internal void UpdateSharedResourceLastFrameIndex([In][IsReadOnly] ref ResourceHandle handle)
		{
		}

		private void ManageSharedRenderGraphResources()
		{
		}

		internal bool CreatePooledResource(InternalRenderGraphContext rgContext, int type, int index)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal bool CreatePooledResource(InternalRenderGraphContext rgContext, [In][IsReadOnly] ref ResourceHandle handle)
		{
			return false;
		}

		private bool CreateTextureCallback(InternalRenderGraphContext rgContext, IRenderGraphResource res)
		{
			return false;
		}

		internal bool ClearResource(InternalRenderGraphContext rgContext, int type, int index)
		{
			return false;
		}

		private void ClearTexture(InternalRenderGraphContext rgContext, TextureResource resource)
		{
		}

		internal void ReleasePooledResource(InternalRenderGraphContext rgContext, int type, int index)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal void ReleasePooledResource(InternalRenderGraphContext rgContext, [In][IsReadOnly] ref ResourceHandle handle)
		{
		}

		private void ReleaseTextureCallback(InternalRenderGraphContext rgContext, IRenderGraphResource res)
		{
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		private void ValidateTextureDesc([In][IsReadOnly] ref TextureDesc desc)
		{
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		private void ValidateRendererListDesc([In][IsReadOnly] ref RendererListDesc desc)
		{
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		private void ValidateBufferDesc([In][IsReadOnly] ref BufferDesc desc)
		{
		}

		internal void CreateRendererLists(List<RendererListHandle> rendererLists, ScriptableRenderContext context, bool manualDispatch = false)
		{
		}

		internal void Clear(bool onException)
		{
		}

		internal void PurgeUnusedGraphicsResources()
		{
		}

		internal void Cleanup()
		{
		}

		private void LogResources()
		{
		}

		internal void FlushLogs()
		{
		}
	}
}
