using System.Collections.Generic;

namespace UMX3rdParty.Poly2Tri
{
	public class ConstrainedPointSet : PointSet
	{
		public int[] EdgeIndex { get; private set; }

		public override TriangulationMode TriangulationMode
		{
			get
			{
				return TriangulationMode.Unconstrained;
			}
		}

		public ConstrainedPointSet(List<TriangulationPoint> points, int[] index)
			: base(null)
		{
		}

		public override void Prepare(TriangulationContext tcx)
		{
		}
	}
}
