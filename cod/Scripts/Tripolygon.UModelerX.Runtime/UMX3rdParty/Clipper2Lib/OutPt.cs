using System.Runtime.CompilerServices;

namespace UMX3rdParty.Clipper2Lib
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class OutPt
	{
		public Point64 pt;

		[Nullable(2)]
		public OutPt next;

		public OutPt prev;

		public OutRec outrec;

		[Nullable(2)]
		public HorzSegment horz;

		public OutPt(Point64 pt, OutRec outrec)
		{
		}
	}
}
