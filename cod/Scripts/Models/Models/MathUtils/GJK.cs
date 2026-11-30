using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.MathUtils.GJKData;
using Unity.Mathematics;

namespace Models.MathUtils
{
	public static class GJK
	{
		public const int NoIntersectionCode = 0;

		public const int SmallIntersectionCode = 1;

		public const int DeepIntersectionCode = 2;

		public static void DistancePolygonPolygon([In][IsReadOnly] ref ReadOnlySpan<float3> polygon1, int polygon1Length, [In][IsReadOnly] ref ReadOnlySpan<float3> polygon2, int polygon2Length, int maxIterations, ref GJKSimplexData cache)
		{
		}

		public static void GetClosestPointsFromSimplex(ref GJKSimplexData simplex, out Vector3 closestPoint1, out Vector3 closestPoint2)
		{
			closestPoint1 = default(Vector3);
			closestPoint2 = default(Vector3);
		}

		public static void GetClosestPointsFromSimplex(ref GJKSimplexData simplex, out float3 closestPoint1, out float3 closestPoint2)
		{
			closestPoint1 = default(float3);
			closestPoint2 = default(float3);
		}

		private static int DistancePolygonPolygonCalculation(int simplexVerticesCount, [In][IsReadOnly] ref Span<GJKSimplexVertexData> simplexVertices, [In][IsReadOnly] ref ReadOnlySpan<float3> polygon1, int polygon1Length, [In][IsReadOnly] ref ReadOnlySpan<float3> polygon2, int polygon2Length, int maxIterations)
		{
			return 0;
		}

		private static int FindSupportPoint([In][IsReadOnly] ref ReadOnlySpan<float3> polygon, int polygonLength, float directionX, float directionY, float directionZ, float minDistance)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int GetIntersectionCodeFromSimplex(ref GJKSimplexData simplex)
		{
			return 0;
		}

		public static int GetFeatureDataFromSimplex(ref GJKSimplexData cache, bool useIndexB, [In][IsReadOnly] ref Span<int> featurePolygonVerticesResult)
		{
			return 0;
		}
	}
}
