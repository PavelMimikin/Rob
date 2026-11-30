using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UMX3rdParty.Clipper2Lib
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	internal struct LocMinSorter : IComparer<LocalMinima>
	{
		[IsReadOnly]
		public int Compare(LocalMinima locMin1, LocalMinima locMin2)
		{
			return 0;
		}
	}
}
