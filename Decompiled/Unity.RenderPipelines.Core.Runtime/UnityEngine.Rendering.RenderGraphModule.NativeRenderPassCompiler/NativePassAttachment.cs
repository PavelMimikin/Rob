using System.Diagnostics;

namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

[DebuggerDisplay("Res({handle.index}) : {loadAction} : {storeAction} : {memoryless}")]
internal readonly struct NativePassAttachment(in ResourceHandle handle, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction, bool memoryless, int mipLevel, int depthSlice)
{
	public readonly ResourceHandle handle = default;

	public readonly RenderBufferLoadAction loadAction = (RenderBufferLoadAction)0;

	public readonly RenderBufferStoreAction storeAction = (RenderBufferStoreAction)0;

	public readonly bool memoryless = false;

	public readonly int mipLevel = 0;

	public readonly int depthSlice = 0;
}
