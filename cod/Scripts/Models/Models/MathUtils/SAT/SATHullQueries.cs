using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.MathUtils.SAT.Data;
using Models.Physics.Shapes.Data.Hull;
using Unity.Collections;
using Unity.Mathematics;

namespace Models.MathUtils.SAT
{
	public static class SATHullQueries
	{
		public static void FaceQuery([In][IsReadOnly] ref HullShapeData hull1, int vertexCount2, [In][IsReadOnly] ref NativeArray<float3> vertices2, [In][IsReadOnly] ref float4x4 t1to2, out HullSATFaceQueryResultData result)
		{
			result = default(HullSATFaceQueryResultData);
		}

		public static float SingleFaceQuery([In][IsReadOnly] ref HullShapeData hull1, int faceIndex1, int vertexCount2, [In][IsReadOnly] ref NativeArray<float3> vertices2, [In][IsReadOnly] ref float4x4 t1to2)
		{
			return 0f;
		}

		public static void EdgeQuery([In][IsReadOnly] ref HullShapeData hull1, [In][IsReadOnly] ref HullShapeData hull2, [In][IsReadOnly] ref float4x4 transformMatrix1, [In][IsReadOnly] ref float4x4 transformMatrix2, [In][IsReadOnly] ref Span<SATEdgeCacheData> edgesCache, out HullSATEdgeQueryResultData result)
		{
			result = default(HullSATEdgeQueryResultData);
		}

		public static bool SingleEdgeQuery([In][IsReadOnly] ref HullShapeData hull1, int edgeIndex1, [In][IsReadOnly] ref HullShapeData hull2, int edgeIndex2, [In][IsReadOnly] ref float4x4 transformMatrix1, [In][IsReadOnly] ref float4x4 transformMatrix2, out float distance)
		{
			distance = default(float);
			return false;
		}
	}
}
