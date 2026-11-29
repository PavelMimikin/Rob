using Models.Physics.Shapes.Data.Hull;
using Unity.Mathematics;

namespace Models.Physics.Shapes.Hull.Factory;

public static class HullFactory
{
	public static void BuildBoxHull(ref HullShapeData hull, float width, float height, float length)
	{
	}

	public static void BuildCylinderHull(ref HullShapeData hull, float length, float radius, int roundingDegree)
	{
	}

	public static void BuildTetrahedronHull(ref HullShapeData hull, in float3 a, in float3 b, in float3 c, in float3 d)
	{
	}

	public static void BuildTriangleHull(ref HullShapeData hull, in float3 a, in float3 b, in float3 c)
	{
	}
}
