using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using Models.MathUtils.EPAData;
using Models.MathUtils.GJKData;
using Unity.Mathematics;

namespace Models.MathUtils;

public static class EPA
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static EPAResultData BuildResultData()
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static EPACacheData BuildCacheData()
	{
		return default;
	}

	public static bool ExpandPolytope(in ReadOnlySpan<float3> polygonA, int polygonALength, in ReadOnlySpan<float3> polygonB, int polygonBLength, ref GJKSimplexData simplex, int maxIterations, ref EPACacheData cache, ref EPAResultData result)
	{
		return false;
	}

	private static void InitializePolytopeFromSimplex(in Span<GJKSimplexVertexData> simplexVertices, in Span<EPAPolytopeFace> faces, in Span<EPAPolytopeVertex> vertices)
	{
	}

	private static void CalculateFacesPlanes(in Span<EPAPolytopeFace> faces, in Span<EPAPolytopeVertex> vertices, int facesStartIndex, int facesEndIndex)
	{
	}

	private static int FindSupportPoint(in ReadOnlySpan<float3> polygon, int polygonLength, float directionX, float directionY, float directionZ)
	{
		return 0;
	}

	private static (int, int) ExpandPolytopeBySupportPoint(int facesCount, ref Span<EPAPolytopeFace> faces, int verticesCount, ref Span<EPAPolytopeVertex> vertices, in float3 supportPoint, in float3 supportPointA, int supportPointIndexA, in float3 supportPointB, int supportPointIndexB, ref EPACacheData cache)
	{
		return default;
	}

	public static void CalculateManifoldPointDataFromResult(ref EPAResultData result, out Vector3 worldPositionOnA, out Vector3 worldPositionOnB, out Vector3 worldNormalOnB, out float distance)
	{
		worldPositionOnA = default;
		worldPositionOnB = default;
		worldNormalOnB = default;
		distance = default;
	}

	public static void CalculateManifoldPointDataFromResult(ref EPAResultData result, out float3 worldPositionOnA, out float3 worldPositionOnB, out float3 worldNormalOnB, out float distance)
	{
		worldPositionOnA = default;
		worldPositionOnB = default;
		worldNormalOnB = default;
		distance = default;
	}

	public static int GetFeatureDataFromResult(ref EPAResultData result, bool useIndexB, in Span<int> featurePolygonVerticesResult)
	{
		return 0;
	}

	private static void AssertFaces(int closestFaceIndex, in ReadOnlySpan<float3> polygonA, int polygonALength, in ReadOnlySpan<float3> polygonB, int polygonBLength, int facesCount, in Span<EPAPolytopeFace> faces, int simplexVerticesCount, in Span<GJKSimplexVertexData> simplexVertices)
	{
	}
}
