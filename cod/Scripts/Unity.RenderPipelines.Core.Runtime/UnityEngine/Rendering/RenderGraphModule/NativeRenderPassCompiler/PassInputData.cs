using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler
{
	[IsReadOnly]
	[DebuggerDisplay("PassInputData: Res({resource.index})")]
	internal struct PassInputData
	{
		public readonly ResourceHandle resource;

		public PassInputData([In][IsReadOnly] ref ResourceHandle resource)
		{
			this.resource = default(ResourceHandle);
		}
	}
}
