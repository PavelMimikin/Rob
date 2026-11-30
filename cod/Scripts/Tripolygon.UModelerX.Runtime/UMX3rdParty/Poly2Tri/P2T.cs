namespace UMX3rdParty.Poly2Tri
{
	public static class P2T
	{
		private static TriangulationAlgorithm _defaultAlgorithm;

		public static void Triangulate(PolygonSet ps)
		{
		}

		public static bool Triangulate(Polygon p)
		{
			return false;
		}

		public static void Triangulate(ConstrainedPointSet cps)
		{
		}

		public static void Triangulate(PointSet ps)
		{
		}

		public static TriangulationContext CreateContext(TriangulationAlgorithm algorithm)
		{
			return null;
		}

		public static bool Triangulate(TriangulationAlgorithm algorithm, Triangulatable t)
		{
			return false;
		}

		public static bool Triangulate(TriangulationContext tcx)
		{
			return false;
		}

		public static void Warmup()
		{
		}
	}
}
