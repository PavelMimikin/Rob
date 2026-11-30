using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler
{
	[IsReadOnly]
	[DebuggerDisplay("PassFragmentData: Res({resource.index}):{accessFlags}")]
	internal struct PassFragmentData
	{
		public readonly ResourceHandle resource;

		public readonly AccessFlags accessFlags;

		public readonly int mipLevel;

		public readonly int depthSlice;

		public PassFragmentData([In][IsReadOnly] ref ResourceHandle handle, AccessFlags flags, int mipLevel, int depthSlice)
		{
			resource = default(ResourceHandle);
			accessFlags = AccessFlags.None;
			this.mipLevel = 0;
			this.depthSlice = 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public override int GetHashCode()
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool SameSubResource([In][IsReadOnly] ref PassFragmentData x, [In][IsReadOnly] ref PassFragmentData y)
		{
			return false;
		}
	}
}
