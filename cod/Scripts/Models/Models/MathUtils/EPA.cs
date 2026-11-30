using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.MathUtils.EPAData;
using Models.MathUtils.GJKData;
using Unity.Mathematics;

namespace Models.MathUtils
{
	public static class EPA
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static EPAResultData BuildResultData()
		{
			return default(EPAResultData);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static EPACacheData BuildCacheData()
		{
			return default(EPACacheData);
		}

		public static bool ExpandPolytope([In][IsReadOnly] ref ReadOnlySpan<float3> polygonA, int polygonALength, [In][IsReadOnly] ref ReadOnlySpan<float3> polygonB, int polygonBLength, ref GJKSimplexData simplex, int maxIterations, ref EPACacheData cache, ref EPAResultData result)
		{
			return false;
		}

		private static void InitializePolytopeFromSimplex([In][IsReadOnly] ref Span<GJKSimplexVertexData> simplexVertices, [In][IsReadOnly] ref Span<EPAPolytopeFace> faces, [In][IsReadOnly] ref Span<EPAPolytopeVertex> vertices)
		{
		}

		private static void CalculateFacesPlanes([In][IsReadOnly] ref Span<EPAPolytopeFace> faces, [In][IsReadOnly] ref Span<EPAPolytopeVertex> vertices, int facesStartIndex, int facesEndIndex)
		{
		}

		private static int FindSupportPoint([In][IsReadOnly] ref ReadOnlySpan<float3> polygon, int polygonLength, float directionX, float directionY, float directionZ)
		{
			return 0;
		}

		private static ValueTuple<int, int> ExpandPolytopeBySupportPoint(int facesCount, ref Span<EPAPolytopeFace> faces, int verticesCount, ref Span<EPAPolytopeVertex> vertices, [In][IsReadOnly] ref float3 supportPoint, [In][IsReadOnly] ref float3 supportPointA, int supportPointIndexA, [In][IsReadOnly] ref float3 supportPointB, int supportPointIndexB, ref EPACacheData cache)
		{
			return default(ValueTuple<int, int>);
		}

		public static void CalculateManifoldPointDataFromResult(ref EPAResultData result, out Vector3 worldPositionOnA, out Vector3 worldPositionOnB, out Vector3 worldNormalOnB, out float distance)
		{
			worldPositionOnA = default(Vector3);
			worldPositionOnB = default(Vector3);
			worldNormalOnB = default(Vector3);
			distance = default(float);
		}

		public static void CalculateManifoldPointDataFromResult(ref EPAResultData result, out float3 worldPositionOnA, out float3 worldPositionOnB, out float3 worldNormalOnB, out float distance)
		{
			worldPositionOnA = default(float3);
			worldPositionOnB = default(float3);
			worldNormalOnB = default(float3);
			distance = default(float);
		}

		public static int GetFeatureDataFromResult(ref EPAResultData result, bool useIndexB, [In][IsReadOnly] ref Span<int> featurePolygonVerticesResult)
		{
			return 0;
		}

		private static void AssertFaces(int closestFaceIndex, [In][IsReadOnly] ref ReadOnlySpan<float3> polygonA, int polygonALength, [In][IsReadOnly] ref ReadOnlySpan<float3> polygonB, int polygonBLength, int facesCount, [In][IsReadOnly] ref Span<EPAPolytopeFace> faces, int simplexVerticesCount, [In][IsReadOnly] ref Span<GJKSimplexVertexData> simplexVertices)
		{
		}
	}
}
