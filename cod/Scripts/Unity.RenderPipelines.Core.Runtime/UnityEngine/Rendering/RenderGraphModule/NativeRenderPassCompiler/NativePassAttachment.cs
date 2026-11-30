using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler
{
	[IsReadOnly]
	[DebuggerDisplay("Res({handle.index}) : {loadAction} : {storeAction} : {memoryless}")]
	internal struct NativePassAttachment
	{
		public readonly ResourceHandle handle;

		public readonly RenderBufferLoadAction loadAction;

		public readonly RenderBufferStoreAction storeAction;

		public readonly bool memoryless;

		public readonly int mipLevel;

		public readonly int depthSlice;

		public NativePassAttachment([In][IsReadOnly] ref ResourceHandle handle, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction, bool memoryless, int mipLevel, int depthSlice)
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			this.handle = default(ResourceHandle);
			this.loadAction = (RenderBufferLoadAction)0;
			this.storeAction = (RenderBufferStoreAction)0;
			this.memoryless = false;
			this.mipLevel = 0;
			this.depthSlice = 0;
		}
	}
}
