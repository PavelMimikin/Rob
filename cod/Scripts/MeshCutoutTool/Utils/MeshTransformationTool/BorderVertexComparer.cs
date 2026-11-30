using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Utils.MeshTransformationTool
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	[IsReadOnly]
	internal struct BorderVertexComparer : IComparer<BorderVertex>
	{
		public static readonly BorderVertexComparer instance;

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public int Compare(BorderVertex x, BorderVertex y)
		{
			return 0;
		}
	}
}
