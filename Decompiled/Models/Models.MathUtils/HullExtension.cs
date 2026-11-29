using System;
using System.Numerics;
using Models.Physics.Shapes.Data.Common;
using Models.Physics.Shapes.Data.Hull;
using Unity.Collections;
using Unity.Mathematics;

namespace Models.MathUtils;

public static class HullExtension
{
	public static Vector3 GetLocalSupportVertex(int hullVertexCount, in Span<Vector3> hullVertices, in Vector3 localDirection)
	{
		return default;
	}

	public static float3 GetLocalSupportVertex(int hullVertexCount, in NativeArray<float3> hullVertices, in float3 localDirection)
	{
		return default;
	}

	public static int GetLocalSupportVertexIndex(int hullVertexCount, in Span<Vector3> hullVertices, in Vector3 localDirection)
	{
		return 0;
	}

	public static int GetLocalSupportVertexIndex(int hullVertexCount, in NativeArray<float3> hullVertices, in float3 localDirection)
	{
		return 0;
	}

	public static Vector2 ProjectOnLocalAxis(int hullVertexCount, in ReadOnlySpan<Vector3> hullVertices, in Vector3 localAxis)
	{
		return default;
	}

	public static float2 ProjectOnLocalAxis(int hullVertexCount, in ReadOnlySpan<float3> hullVertices, in float3 localAxis)
	{
		return default;
	}

	public static Vector2 ProjectOnWorldAxis(in Span<float> transformMatrix, int hullVertexCount, in Span<Vector3> hullVertices, in Vector3 worldAxis)
	{
		return default;
	}

	public static float2 ProjectOnWorldAxis(in float4x4 transformMatrix, int hullVertexCount, in NativeArray<float3> hullVertices, in float3 worldAxis)
	{
		return default;
	}

	public static float3 GetFaceLocalCentroid(in HullShapeData hull, int faceIndex)
	{
		return default;
	}

	public static bool IsMinkowskiFace(in Vector3 a, in Vector3 b, in Vector3 c, in Vector3 d)
	{
		return false;
	}

	public static bool IsMinkowskiFace(in Vector3 a, in Vector3 b, in Vector3 c, in Vector3 d, in Vector3 BxA, in Vector3 DxC)
	{
		return false;
	}

	public static bool IsMinkowskiFace(in float3 a, in float3 b, in float3 c, in float3 d)
	{
		return false;
	}

	public static bool IsMinkowskiFace(in float3 a, in float3 b, in float3 c, in float3 d, in float3 BxA, in float3 DxC)
	{
		return false;
	}

	public static float DistanceOnMinkowskiFace(in Vector3 position1, in Vector3 edge1Point, in Vector3 edge1, in Vector3 edge2Point, in Vector3 edge2)
	{
		return 0f;
	}

	public static float DistanceOnMinkowskiFace(in float3 position1, in float3 edge1Point, in float3 edge1, in float3 edge2Point, in float3 edge2)
	{
		return 0f;
	}

	public static void BuildPolygonFromFace(in HullShapeData hull, int faceIndex, out int vertexCount, in Span<float3> vertices, out PlaneData plane)
	{
		vertexCount = default;
		plane = default;
	}

	public static int FindMostAntiParallelFaceIndex(int faceCount, in NativeArray<PlaneData> planes, in float3 direction)
	{
		return 0;
	}

	public static void CollectFaceEdgesWithoutTwins(in HullShapeData hull, int faceIndex, ref NativeHashSet<int> edges)
	{
	}
}
