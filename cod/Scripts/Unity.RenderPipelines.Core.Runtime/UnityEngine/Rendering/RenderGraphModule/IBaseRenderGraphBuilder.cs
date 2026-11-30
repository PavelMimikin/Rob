using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.Rendering.RenderGraphModule
{
	[MovedFrom(true, "UnityEngine.Experimental.Rendering.RenderGraphModule", "UnityEngine.Rendering.RenderGraphModule", null)]
	public interface IBaseRenderGraphBuilder : IDisposable
	{
		void UseTexture([In][IsReadOnly] ref TextureHandle input, AccessFlags flags = AccessFlags.Read);

		void UseGlobalTexture(int propertyId, AccessFlags flags = AccessFlags.Read);

		void UseAllGlobalTextures(bool enable);

		void SetGlobalTextureAfterPass([In][IsReadOnly] ref TextureHandle input, int propertyId);

		BufferHandle UseBuffer([In][IsReadOnly] ref BufferHandle input, AccessFlags flags = AccessFlags.Read);

		TextureHandle CreateTransientTexture([In][IsReadOnly] ref TextureDesc desc);

		TextureHandle CreateTransientTexture([In][IsReadOnly] ref TextureHandle texture);

		BufferHandle CreateTransientBuffer([In][IsReadOnly] ref BufferDesc desc);

		BufferHandle CreateTransientBuffer([In][IsReadOnly] ref BufferHandle computebuffer);

		void UseRendererList([In][IsReadOnly] ref RendererListHandle input);

		void EnableAsyncCompute(bool value);

		void AllowPassCulling(bool value);

		void AllowGlobalStateModification(bool value);

		void EnableFoveatedRasterization(bool value);

		void GenerateDebugData(bool value);
	}
}
