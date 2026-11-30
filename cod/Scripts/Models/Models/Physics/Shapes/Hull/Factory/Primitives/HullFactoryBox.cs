using System.Diagnostics;
using Models.Physics.Shapes.Data.Common;
using Models.Physics.Shapes.Data.Hull;
using Unity.Mathematics;

namespace Models.Physics.Shapes.Hull.Factory.Primitives
{
	public static class HullFactoryBox
	{
		private static readonly float3[] _referenceVertices;

		private static readonly HullHalfEdgeData[] _referenceEdges;

		private static readonly HullFaceData[] _referenceFaces;

		private static readonly PlaneData[] _referencePlanes;

		public static void BuildBoxHull(ref HullShapeData hull, float width, float height, float length)
		{
		}

		[Conditional("DEVELOP")]
		private static void AssertBoxParams(float width, float height, float length)
		{
		}
	}
}
