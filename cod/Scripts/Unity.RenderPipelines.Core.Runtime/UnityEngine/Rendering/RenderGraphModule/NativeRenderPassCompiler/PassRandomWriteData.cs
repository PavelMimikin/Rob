using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler
{
	[IsReadOnly]
	[DebuggerDisplay("PassRandomWriteData: Res({resource.index}):{index}:{preserveCounterValue}")]
	internal struct PassRandomWriteData
	{
		public readonly ResourceHandle resource;

		public readonly int index;

		public readonly bool preserveCounterValue;

		public PassRandomWriteData([In][IsReadOnly] ref ResourceHandle resource, int index, bool preserveCounterValue)
		{
			this.resource = default(ResourceHandle);
			this.index = 0;
			this.preserveCounterValue = false;
		}

		public override int GetHashCode()
		{
			return 0;
		}
	}
}
