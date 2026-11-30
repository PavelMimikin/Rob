using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.Shapes.Data.Hull;
using Unity.Mathematics;

namespace Models.Physics.Shapes.Hull.Factory
{
	public static class HullFactory
	{
		public static void BuildBoxHull(ref HullShapeData hull, float width, float height, float length)
		{
		}

		public static void BuildCylinderHull(ref HullShapeData hull, float length, float radius, int roundingDegree)
		{
		}

		public static void BuildTetrahedronHull(ref HullShapeData hull, [In][IsReadOnly] ref float3 a, [In][IsReadOnly] ref float3 b, [In][IsReadOnly] ref float3 c, [In][IsReadOnly] ref float3 d)
		{
		}

		public static void BuildTriangleHull(ref HullShapeData hull, [In][IsReadOnly] ref float3 a, [In][IsReadOnly] ref float3 b, [In][IsReadOnly] ref float3 c)
		{
		}
	}
}
