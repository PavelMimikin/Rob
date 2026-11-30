using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace UMX3rdParty.Clipper2Lib
{
	[NullableContext(2)]
	[Nullable(0)]
	internal class OutRec
	{
		public int idx;

		public OutRec owner;

		public Active frontEdge;

		public Active backEdge;

		public OutPt pts;

		public PolyPathBase polypath;

		public Rect64 bounds;

		[Nullable(1)]
		public Path64 path;

		public bool isOpen;

		public List<int> splits;

		public OutRec recursiveSplit;
	}
}
