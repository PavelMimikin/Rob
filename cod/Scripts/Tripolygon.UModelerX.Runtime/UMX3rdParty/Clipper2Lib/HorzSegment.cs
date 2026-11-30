using System.Runtime.CompilerServices;

namespace UMX3rdParty.Clipper2Lib
{
	[NullableContext(2)]
	[Nullable(0)]
	internal class HorzSegment
	{
		public OutPt leftOp;

		public OutPt rightOp;

		public bool leftToRight;

		[NullableContext(1)]
		public HorzSegment(OutPt op)
		{
		}
	}
}
