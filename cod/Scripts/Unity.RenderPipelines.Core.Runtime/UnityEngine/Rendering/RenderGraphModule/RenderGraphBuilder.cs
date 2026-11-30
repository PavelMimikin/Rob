using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.Rendering.RenderGraphModule
{
	[MovedFrom(true, "UnityEngine.Experimental.Rendering.RenderGraphModule", "UnityEngine.Rendering.RenderGraphModule", null)]
	[Obsolete("RenderGraphBuilder is deprecated, use IComputeRenderGraphBuilder/IRasterRenderGraphBuilder/IUnsafeRenderGraphBuilder instead.")]
	public struct RenderGraphBuilder : IDisposable
	{
		private RenderGraphPass m_RenderPass;

		private RenderGraphResourceRegistry m_Resources;

		private RenderGraph m_RenderGraph;

		private bool m_Disposed;

		public TextureHandle UseColorBuffer([In][IsReadOnly] ref TextureHandle input, int index)
		{
			return default(TextureHandle);
		}

		public TextureHandle UseDepthBuffer([In][IsReadOnly] ref TextureHandle input, DepthAccess flags)
		{
			return default(TextureHandle);
		}

		public TextureHandle ReadTexture([In][IsReadOnly] ref TextureHandle input)
		{
			return default(TextureHandle);
		}

		public TextureHandle WriteTexture([In][IsReadOnly] ref TextureHandle input)
		{
			return default(TextureHandle);
		}

		public TextureHandle ReadWriteTexture([In][IsReadOnly] ref TextureHandle input)
		{
			return default(TextureHandle);
		}

		public TextureHandle CreateTransientTexture([In][IsReadOnly] ref TextureDesc desc)
		{
			return default(TextureHandle);
		}

		public TextureHandle CreateTransientTexture([In][IsReadOnly] ref TextureHandle texture)
		{
			return default(TextureHandle);
		}

		public RayTracingAccelerationStructureHandle WriteRayTracingAccelerationStructure([In][IsReadOnly] ref RayTracingAccelerationStructureHandle input)
		{
			return default(RayTracingAccelerationStructureHandle);
		}

		public RayTracingAccelerationStructureHandle ReadRayTracingAccelerationStructure([In][IsReadOnly] ref RayTracingAccelerationStructureHandle input)
		{
			return default(RayTracingAccelerationStructureHandle);
		}

		public RendererListHandle UseRendererList([In][IsReadOnly] ref RendererListHandle input)
		{
			return default(RendererListHandle);
		}

		public BufferHandle ReadBuffer([In][IsReadOnly] ref BufferHandle input)
		{
			return default(BufferHandle);
		}

		public BufferHandle WriteBuffer([In][IsReadOnly] ref BufferHandle input)
		{
			return default(BufferHandle);
		}

		public BufferHandle CreateTransientBuffer([In][IsReadOnly] ref BufferDesc desc)
		{
			return default(BufferHandle);
		}

		public BufferHandle CreateTransientBuffer([In][IsReadOnly] ref BufferHandle graphicsbuffer)
		{
			return default(BufferHandle);
		}

		public void SetRenderFunc<PassData>(BaseRenderFunc<PassData, RenderGraphContext> renderFunc) where PassData : class, new()
		{
		}

		public void EnableAsyncCompute(bool value)
		{
		}

		public void AllowPassCulling(bool value)
		{
		}

		public void EnableFoveatedRasterization(bool value)
		{
		}

		public void Dispose()
		{
		}

		public void AllowRendererListCulling(bool value)
		{
		}

		public RendererListHandle DependsOn([In][IsReadOnly] ref RendererListHandle input)
		{
			return default(RendererListHandle);
		}

		internal RenderGraphBuilder(RenderGraphPass renderPass, RenderGraphResourceRegistry resources, RenderGraph renderGraph)
		{
			m_RenderPass = null;
			m_Resources = null;
			m_RenderGraph = null;
			m_Disposed = false;
		}

		private void Dispose(bool disposing)
		{
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		private void CheckResource([In][IsReadOnly] ref ResourceHandle res, bool checkTransientReadWrite = true)
		{
		}

		internal void GenerateDebugData(bool value)
		{
		}
	}
}
