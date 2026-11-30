namespace UMX3rdParty.Poly2Tri
{
	public class PolygonPoint : TriangulationPoint
	{
		public PolygonPoint Next { get; set; }

		public PolygonPoint Previous { get; set; }

		public PolygonPoint(double x, double y, int inID)
			: base(0.0, 0.0)
		{
		}

		public PolygonPoint(double x, double y)
			: base(0.0, 0.0)
		{
		}
	}
}
