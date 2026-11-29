using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

[DebuggerDisplay("PassFragmentData: Res({resource.index}):{accessFlags}")]
internal readonly struct PassFragmentData(in ResourceHandle handle, AccessFlags flags, int mipLevel, int depthSlice)
{
	public readonly ResourceHandle resource = default;

	public readonly AccessFlags accessFlags = AccessFlags.None;

	public readonly int mipLevel = 0;

	public readonly int depthSlice = 0;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override int GetHashCode()
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool SameSubResource(in PassFragmentData x, in PassFragmentData y)
	{
		return false;
	}
}
