using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.MathUtils.GJKData;
using Models.Physics.Shapes.Data.Hull;
using Unity.Mathematics;

namespace Models.Physics.Intersections.Tests
{
	public static class SphereHullIntersectionTest
	{
		private const int _gjkMaxIterationsCount = 20;

		private static GJKSimplexData _gjkSimplexData;

		private static float3[] _hullPolygon;

		public static bool Test([In][IsReadOnly] ref Vector3 sphereCenter, float sphereRadius, [In][IsReadOnly] ref Vector3 hullPosition, [In][IsReadOnly] ref Quaternion hullOrientation, [In][IsReadOnly] ref HullShapeData hull)
		{
			return false;
		}
	}
}
