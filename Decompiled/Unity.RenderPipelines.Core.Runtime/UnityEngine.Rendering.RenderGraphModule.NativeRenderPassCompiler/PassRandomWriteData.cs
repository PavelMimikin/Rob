using System.Diagnostics;

namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

[DebuggerDisplay("PassRandomWriteData: Res({resource.index}):{index}:{preserveCounterValue}")]
internal readonly struct PassRandomWriteData(in ResourceHandle resource, int index, bool preserveCounterValue)
{
	public readonly ResourceHandle resource = default;

	public readonly int index = 0;

	public readonly bool preserveCounterValue = false;

	public override int GetHashCode()
	{
		return 0;
	}
}
