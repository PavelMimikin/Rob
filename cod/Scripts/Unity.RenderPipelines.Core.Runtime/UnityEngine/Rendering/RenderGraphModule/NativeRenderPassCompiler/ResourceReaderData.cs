using System.Runtime.CompilerServices;

namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler
{
	[IsReadOnly]
	internal struct ResourceReaderData
	{
		public readonly int passId;

		public readonly int inputSlot;

		public ResourceReaderData(int _passId, int _inputSlot)
		{
			passId = 0;
			inputSlot = 0;
		}
	}
}
