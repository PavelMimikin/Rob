namespace Models.Physics.Shapes.Hull.Settings
{
	public static class HullSettings
	{
		public const int MinVertexCount = 3;

		public const int MinEdgeCount = 6;

		public const int MinFaceCount = 2;

		public const int QuickHullSolveCoplanarFacesMaxIterationsCount = 100;

		public const int QuickHullSolveVertexPositionMaxIterationCount = 300;

		public const float QuickHullSameVertexDistanceEps = 0.1f;

		public const float QuickHullSameVertexDistanceSqrEps = 0.010000001f;

		public const float QuickHullVertexOnLineDistanceEps = 0.001f;

		public const float QuickHullVertexOnLineDistanceSqrEps = 1.0000001E-06f;

		public const float QuickHullVertexOnPlaneDistanceEps = 0.001f;

		public const float QuickHullPlaneNormalLengthEps = 0.001f;

		public const float QuickHullSameNormalDot = 0.999f;

		public const float QuickHullFaceConvexityDotEps = 1E-05f;

		public const float QuickHullEdgeConvexityDotEps = 1E-05f;

		public const float FactorySameVertexDistanceEps = 0.0001f;

		public const float FactorySameVertexDistanceSqrEps = 9.999999E-09f;

		public const float FactoryVertexOnLineDistanceEps = 0.0001f;

		public const float FactoryVertexOnLineDistanceSqrEps = 1.0000001E-06f;

		public const float FactoryVertexOnPlaneDistanceEps = 0.0001f;
	}
}
