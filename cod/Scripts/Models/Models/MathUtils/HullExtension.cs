using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.Shapes.Data.Common;
using Models.Physics.Shapes.Data.Hull;
using Unity.Collections;
using Unity.Mathematics;

namespace Models.MathUtils
{
	public static class HullExtension
	{
		public static Vector3 GetLocalSupportVertex(int hullVertexCount, [In][IsReadOnly] ref Span<Vector3> hullVertices, [In][IsReadOnly] ref Vector3 localDirection)
		{
			return default(Vector3);
		}

		public static float3 GetLocalSupportVertex(int hullVertexCount, [In][IsReadOnly] ref NativeArray<float3> hullVertices, [In][IsReadOnly] ref float3 localDirection)
		{
			return default(float3);
		}

		public static int GetLocalSupportVertexIndex(int hullVertexCount, [In][IsReadOnly] ref Span<Vector3> hullVertices, [In][IsReadOnly] ref Vector3 localDirection)
		{
			return 0;
		}

		public static int GetLocalSupportVertexIndex(int hullVertexCount, [In][IsReadOnly] ref NativeArray<float3> hullVertices, [In][IsReadOnly] ref float3 localDirection)
		{
			return 0;
		}

		public static Vector2 ProjectOnLocalAxis(int hullVertexCount, [In][IsReadOnly] ref ReadOnlySpan<Vector3> hullVertices, [In][IsReadOnly] ref Vector3 localAxis)
		{
			return default(Vector2);
		}

		public static float2 ProjectOnLocalAxis(int hullVertexCount, [In][IsReadOnly] ref ReadOnlySpan<float3> hullVertices, [In][IsReadOnly] ref float3 localAxis)
		{
			return default(float2);
		}

		public static Vector2 ProjectOnWorldAxis([In][IsReadOnly] ref Span<float> transformMatrix, int hullVertexCount, [In][IsReadOnly] ref Span<Vector3> hullVertices, [In][IsReadOnly] ref Vector3 worldAxis)
		{
			return default(Vector2);
		}

		public static float2 ProjectOnWorldAxis([In][IsReadOnly] ref float4x4 transformMatrix, int hullVertexCount, [In][IsReadOnly] ref NativeArray<float3> hullVertices, [In][IsReadOnly] ref float3 worldAxis)
		{
			return default(float2);
		}

		public static float3 GetFaceLocalCentroid([In][IsReadOnly] ref HullShapeData hull, int faceIndex)
		{
			return default(float3);
		}

		public static bool IsMinkowskiFace([In][IsReadOnly] ref Vector3 a, [In][IsReadOnly] ref Vector3 b, [In][IsReadOnly] ref Vector3 c, [In][IsReadOnly] ref Vector3 d)
		{
			return false;
		}

		public static bool IsMinkowskiFace([In][IsReadOnly] ref Vector3 a, [In][IsReadOnly] ref Vector3 b, [In][IsReadOnly] ref Vector3 c, [In][IsReadOnly] ref Vector3 d, [In][IsReadOnly] ref Vector3 BxA, [In][IsReadOnly] ref Vector3 DxC)
		{
			return false;
		}

		public static bool IsMinkowskiFace([In][IsReadOnly] ref float3 a, [In][IsReadOnly] ref float3 b, [In][IsReadOnly] ref float3 c, [In][IsReadOnly] ref float3 d)
		{
			return false;
		}

		public static bool IsMinkowskiFace([In][IsReadOnly] ref float3 a, [In][IsReadOnly] ref float3 b, [In][IsReadOnly] ref float3 c, [In][IsReadOnly] ref float3 d, [In][IsReadOnly] ref float3 BxA, [In][IsReadOnly] ref float3 DxC)
		{
			return false;
		}

		public static float DistanceOnMinkowskiFace([In][IsReadOnly] ref Vector3 position1, [In][IsReadOnly] ref Vector3 edge1Point, [In][IsReadOnly] ref Vector3 edge1, [In][IsReadOnly] ref Vector3 edge2Point, [In][IsReadOnly] ref Vector3 edge2)
		{
			return 0f;
		}

		public static float DistanceOnMinkowskiFace([In][IsReadOnly] ref float3 position1, [In][IsReadOnly] ref float3 edge1Point, [In][IsReadOnly] ref float3 edge1, [In][IsReadOnly] ref float3 edge2Point, [In][IsReadOnly] ref float3 edge2)
		{
			return 0f;
		}

		public static void BuildPolygonFromFace([In][IsReadOnly] ref HullShapeData hull, int faceIndex, out int vertexCount, [In][IsReadOnly] ref Span<float3> vertices, out PlaneData plane)
		{
			vertexCount = default(int);
			plane = default(PlaneData);
		}

		public static int FindMostAntiParallelFaceIndex(int faceCount, [In][IsReadOnly] ref NativeArray<PlaneData> planes, [In][IsReadOnly] ref float3 direction)
		{
			return 0;
		}

		public static void CollectFaceEdgesWithoutTwins([In][IsReadOnly] ref HullShapeData hull, int faceIndex, ref NativeHashSet<int> edges)
		{
		}
	}
}
