using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.Shapes.Data.Hull;
using Models.Physics.Utils;
using Unity.Mathematics;

namespace Models.MathUtils.SAT
{
	public static class SATHullManifolds
	{
		public static HullContactType GetContactType([In][IsReadOnly] ref HullSATResultData result)
		{
			return HullContactType.NoContact;
		}

		public static int CalculateManifoldFromResult([In][IsReadOnly] ref HullSATResultData result, HullContactType contactType, [In][IsReadOnly] ref HullShapeData hull1, byte surfaceType1, [In][IsReadOnly] ref float4x4 transformMatrix1, [In][IsReadOnly] ref float4x4 invTransformMatrix1, [In][IsReadOnly] ref HullShapeData hull2, byte surfaceType2, [In][IsReadOnly] ref float4x4 transformMatrix2, [In][IsReadOnly] ref float4x4 invTransformMatrix2, [In][IsReadOnly] ref float4x4 t1to2, [In][IsReadOnly] ref float4x4 t2to1, [In][IsReadOnly] ref Span<float3> clippingPolygonCache, int maxContactsCount, [In][IsReadOnly] ref Span<ManifoldPointNative> manifolds)
		{
			return 0;
		}

		public static int CalculateFaceManifold([In][IsReadOnly] ref HullSATFaceQueryResultData faceQueryResult1, [In][IsReadOnly] ref float4x4 transformMatrix1, [In][IsReadOnly] ref float4x4 invTransformMatrix1, [In][IsReadOnly] ref HullShapeData hull1, byte surfaceType1, [In][IsReadOnly] ref float4x4 transformMatrix2, [In][IsReadOnly] ref float4x4 invTransformMatrix2, [In][IsReadOnly] ref HullShapeData hull2, byte surfaceType2, [In][IsReadOnly] ref float4x4 t1to2, bool inverted, [In][IsReadOnly] ref Span<float3> clippingPolygonCache, int maxContactsCount, [In][IsReadOnly] ref Span<ManifoldPointNative> manifolds)
		{
			return 0;
		}

		public static int CalculateEdgeManifold([In][IsReadOnly] ref HullSATEdgeQueryResultData edgeQueryResult, [In][IsReadOnly] ref float4x4 transformMatrix1, [In][IsReadOnly] ref float4x4 invTransformMatrix1, [In][IsReadOnly] ref HullShapeData hull1, byte surfaceType1, [In][IsReadOnly] ref float4x4 transformMatrix2, [In][IsReadOnly] ref float4x4 invTransformMatrix2, [In][IsReadOnly] ref HullShapeData hull2, byte surfaceType2, [In][IsReadOnly] ref Span<ManifoldPointNative> manifolds)
		{
			return 0;
		}
	}
}
