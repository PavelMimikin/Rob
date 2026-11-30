using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnityEngine.Rendering.RenderGraphModule
{
	internal class RenderGraphBuilders : IBaseRenderGraphBuilder, IDisposable, IComputeRenderGraphBuilder, IRasterRenderGraphBuilder, IRenderAttachmentRenderGraphBuilder, IUnsafeRenderGraphBuilder
	{
		private RenderGraphPass m_RenderPass;

		private RenderGraphResourceRegistry m_Resources;

		private RenderGraph m_RenderGraph;

		private bool m_Disposed;

		public void Setup(RenderGraphPass renderPass, RenderGraphResourceRegistry resources, RenderGraph renderGraph)
		{
		}

		public void EnableAsyncCompute(bool value)
		{
		}

		public void AllowPassCulling(bool value)
		{
		}

		public void AllowGlobalStateModification(bool value)
		{
		}

		public void EnableFoveatedRasterization(bool value)
		{
		}

		public BufferHandle CreateTransientBuffer([In][IsReadOnly] ref BufferDesc desc)
		{
			return default(BufferHandle);
		}

		public BufferHandle CreateTransientBuffer([In][IsReadOnly] ref BufferHandle computebuffer)
		{
			return default(BufferHandle);
		}

		public TextureHandle CreateTransientTexture([In][IsReadOnly] ref TextureDesc desc)
		{
			return default(TextureHandle);
		}

		public TextureHandle CreateTransientTexture([In][IsReadOnly] ref TextureHandle texture)
		{
			return default(TextureHandle);
		}

		public void GenerateDebugData(bool value)
		{
		}

		public void Dispose()
		{
		}

		protected virtual void Dispose(bool disposing)
		{
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		private void CheckWriteTo([In][IsReadOnly] ref ResourceHandle handle)
		{
		}

		private ResourceHandle UseTransientResource([In][IsReadOnly] ref ResourceHandle inputHandle)
		{
			return default(ResourceHandle);
		}

		private ResourceHandle UseResource([In][IsReadOnly] ref ResourceHandle inputHandle, AccessFlags flags)
		{
			return default(ResourceHandle);
		}

		public BufferHandle UseBuffer([In][IsReadOnly] ref BufferHandle input, AccessFlags flags)
		{
			return default(BufferHandle);
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		private void CheckNotUseFragment([In][IsReadOnly] ref TextureHandle tex)
		{
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		private void CheckTextureUVOriginIsValid([In][IsReadOnly] ref ResourceHandle handle, TextureResource texRes)
		{
		}

		public void UseTexture([In][IsReadOnly] ref TextureHandle input, AccessFlags flags)
		{
		}

		public void UseGlobalTexture(int propertyId, AccessFlags flags)
		{
		}

		public void UseAllGlobalTextures(bool enable)
		{
		}

		public void SetGlobalTextureAfterPass([In][IsReadOnly] ref TextureHandle input, int propertyId)
		{
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		private void CheckUseFragment([In][IsReadOnly] ref TextureHandle tex, bool isDepth)
		{
		}

		public void SetRenderAttachment(TextureHandle tex, int index, AccessFlags flags, int mipLevel, int depthSlice)
		{
		}

		public void SetInputAttachment(TextureHandle tex, int index, AccessFlags flags, int mipLevel, int depthSlice)
		{
		}

		public void SetRenderAttachmentDepth(TextureHandle tex, AccessFlags flags, int mipLevel, int depthSlice)
		{
		}

		public TextureHandle SetRandomAccessAttachment(TextureHandle input, int index, AccessFlags flags = AccessFlags.Read)
		{
			return default(TextureHandle);
		}

		public void SetShadingRateImageAttachment([In][IsReadOnly] ref TextureHandle tex)
		{
		}

		public BufferHandle UseBufferRandomAccess(BufferHandle input, int index, AccessFlags flags = AccessFlags.Read)
		{
			return default(BufferHandle);
		}

		public BufferHandle UseBufferRandomAccess(BufferHandle input, int index, bool preserveCounterValue, AccessFlags flags = AccessFlags.Read)
		{
			return default(BufferHandle);
		}

		public void SetRenderFunc<PassData>(BaseRenderFunc<PassData, ComputeGraphContext> renderFunc) where PassData : class, new()
		{
		}

		public void SetRenderFunc<PassData>(BaseRenderFunc<PassData, RasterGraphContext> renderFunc) where PassData : class, new()
		{
		}

		public void SetRenderFunc<PassData>(BaseRenderFunc<PassData, UnsafeGraphContext> renderFunc) where PassData : class, new()
		{
		}

		public void UseRendererList([In][IsReadOnly] ref RendererListHandle input)
		{
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		private void CheckResource([In][IsReadOnly] ref ResourceHandle res, bool checkTransientReadWrite = false)
		{
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		private void CheckFrameBufferFetchEmulationIsSupported([In][IsReadOnly] ref TextureHandle tex)
		{
		}

		public void SetShadingRateFragmentSize(ShadingRateFragmentSize shadingRateFragmentSize)
		{
		}

		public void SetShadingRateCombiner(ShadingRateCombinerStage stage, ShadingRateCombiner combiner)
		{
		}

		public void SetExtendedFeatureFlags(ExtendedFeatureFlags extendedFeatureFlags)
		{
		}

		void IRasterRenderGraphBuilder.SetShadingRateImageAttachment([In][IsReadOnly] ref TextureHandle tex)
		{
		}

		void IBaseRenderGraphBuilder.UseTexture([In][IsReadOnly] ref TextureHandle input, AccessFlags flags)
		{
		}

		void IBaseRenderGraphBuilder.SetGlobalTextureAfterPass([In][IsReadOnly] ref TextureHandle input, int propertyId)
		{
		}

		BufferHandle IBaseRenderGraphBuilder.UseBuffer([In][IsReadOnly] ref BufferHandle input, AccessFlags flags)
		{
			return default(BufferHandle);
		}

		TextureHandle IBaseRenderGraphBuilder.CreateTransientTexture([In][IsReadOnly] ref TextureDesc desc)
		{
			return default(TextureHandle);
		}

		TextureHandle IBaseRenderGraphBuilder.CreateTransientTexture([In][IsReadOnly] ref TextureHandle texture)
		{
			return default(TextureHandle);
		}

		BufferHandle IBaseRenderGraphBuilder.CreateTransientBuffer([In][IsReadOnly] ref BufferDesc desc)
		{
			return default(BufferHandle);
		}

		BufferHandle IBaseRenderGraphBuilder.CreateTransientBuffer([In][IsReadOnly] ref BufferHandle computebuffer)
		{
			return default(BufferHandle);
		}

		void IBaseRenderGraphBuilder.UseRendererList([In][IsReadOnly] ref RendererListHandle input)
		{
		}
	}
}
