using System;
using System.Diagnostics;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.Rendering.RenderGraphModule;

[MovedFrom(true, "UnityEngine.Experimental.Rendering.RenderGraphModule", "UnityEngine.Rendering.RenderGraphModule", null)]
[Obsolete("RenderGraphBuilder is deprecated, use IComputeRenderGraphBuilder/IRasterRenderGraphBuilder/IUnsafeRenderGraphBuilder instead.")]
public struct RenderGraphBuilder : IDisposable
{
	private RenderGraphPass m_RenderPass = null;

	private RenderGraphResourceRegistry m_Resources = null;

	private RenderGraph m_RenderGraph = null;

	private bool m_Disposed = false;

	public TextureHandle UseColorBuffer(in TextureHandle input, int index)
	{
		return default;
	}

	public TextureHandle UseDepthBuffer(in TextureHandle input, DepthAccess flags)
	{
		return default;
	}

	public TextureHandle ReadTexture(in TextureHandle input)
	{
		return default;
	}

	public TextureHandle WriteTexture(in TextureHandle input)
	{
		return default;
	}

	public TextureHandle ReadWriteTexture(in TextureHandle input)
	{
		return default;
	}

	public TextureHandle CreateTransientTexture(in TextureDesc desc)
	{
		return default;
	}

	public TextureHandle CreateTransientTexture(in TextureHandle texture)
	{
		return default;
	}

	public RayTracingAccelerationStructureHandle WriteRayTracingAccelerationStructure(in RayTracingAccelerationStructureHandle input)
	{
		return default;
	}

	public RayTracingAccelerationStructureHandle ReadRayTracingAccelerationStructure(in RayTracingAccelerationStructureHandle input)
	{
		return default;
	}

	public RendererListHandle UseRendererList(in RendererListHandle input)
	{
		return default;
	}

	public BufferHandle ReadBuffer(in BufferHandle input)
	{
		return default;
	}

	public BufferHandle WriteBuffer(in BufferHandle input)
	{
		return default;
	}

	public BufferHandle CreateTransientBuffer(in BufferDesc desc)
	{
		return default;
	}

	public BufferHandle CreateTransientBuffer(in BufferHandle graphicsbuffer)
	{
		return default;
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

	public RendererListHandle DependsOn(in RendererListHandle input)
	{
		return default;
	}

	internal RenderGraphBuilder(RenderGraphPass renderPass, RenderGraphResourceRegistry resources, RenderGraph renderGraph)
	{
	}

	private void Dispose(bool disposing)
	{
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	private void CheckResource(in ResourceHandle res, bool checkTransientReadWrite = true)
	{
	}

	internal void GenerateDebugData(bool value)
	{
	}
}
