using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace UMX3rdParty.Clipper2Lib
{
	[NullableContext(2)]
	[Nullable(0)]
	public class OutPt2
	{
		public OutPt2 next;

		public OutPt2 prev;

		public Point64 pt;

		public int ownerIdx;

		public List<OutPt2> edge;

		public OutPt2(Point64 pt)
		{
		}
	}
}
