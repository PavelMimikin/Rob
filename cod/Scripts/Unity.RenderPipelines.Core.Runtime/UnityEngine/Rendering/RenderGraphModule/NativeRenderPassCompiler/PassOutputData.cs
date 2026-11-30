using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler
{
	[IsReadOnly]
	[DebuggerDisplay("PassOutputData: Res({resource.index})")]
	internal struct PassOutputData
	{
		public readonly ResourceHandle resource;

		public PassOutputData([In][IsReadOnly] ref ResourceHandle resource)
		{
			this.resource = default(ResourceHandle);
		}
	}
}
