using System.Numerics;
using Models.MathUtils.GJKData;
using Models.Physics.Shapes.Data.Hull;
using Unity.Mathematics;

namespace Models.Physics.Intersections.Tests;

public static class SphereHullIntersectionTest
{
	private const int _gjkMaxIterationsCount = 20;

	private static GJKSimplexData _gjkSimplexData;

	private static float3[] _hullPolygon;

	public static bool Test(in Vector3 sphereCenter, float sphereRadius, in Vector3 hullPosition, in Quaternion hullOrientation, in HullShapeData hull)
	{
		return false;
	}
}
