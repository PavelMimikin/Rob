using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.MathUtils.SAT.Data;
using Models.Physics.NarrowPhase.Utils;
using Models.Physics.Shapes.Data.Hull;
using Models.Physics.Utils;
using Unity.Mathematics;

namespace Models.MathUtils.SAT
{
	public static class SATHull
	{
		public static int TestManifold([In][IsReadOnly] ref float3 position1, [In][IsReadOnly] ref quaternion orientation1, [In][IsReadOnly] ref HullShapeData hull1, byte surfaceType1, [In][IsReadOnly] ref float3 position2, [In][IsReadOnly] ref quaternion orientation2, [In][IsReadOnly] ref HullShapeData hull2, byte surfaceType2, int maxContactsCount, [In][IsReadOnly] ref Span<SATEdgeCacheData> edgesCache, [In][IsReadOnly] ref Span<float3> clippingPolygonCache, [In][IsReadOnly] ref Span<ManifoldPointNative> manifolds, [In][IsReadOnly] ref NarrowPhaseContactCacheNative contactCachePrev, out NarrowPhaseContactCacheNative contactCache)
		{
			contactCache = default(NarrowPhaseContactCacheNative);
			return 0;
		}

		private static bool TryRestoreManifoldFromCache([In][IsReadOnly] ref float4x4 transformMatrix1, [In][IsReadOnly] ref float4x4 invTransformMatrix1, [In][IsReadOnly] ref float3 position1, [In][IsReadOnly] ref quaternion orientation1, [In][IsReadOnly] ref HullShapeData hull1, byte surfaceType1, [In][IsReadOnly] ref float4x4 transformMatrix2, [In][IsReadOnly] ref float4x4 invTransformMatrix2, [In][IsReadOnly] ref float3 position2, [In][IsReadOnly] ref quaternion orientation2, [In][IsReadOnly] ref HullShapeData hull2, byte surfaceType2, [In][IsReadOnly] ref float4x4 t1to2, [In][IsReadOnly] ref float4x4 t2to1, int maxContactsCount, [In][IsReadOnly] ref Span<float3> clippingPolygonCache, [In][IsReadOnly] ref Span<ManifoldPointNative> manifolds, [In][IsReadOnly] ref NarrowPhaseContactCacheNative contactCachePrev, out NarrowPhaseContactCacheNative contactCache, out int contactPointsCount)
		{
			contactCache = default(NarrowPhaseContactCacheNative);
			contactPointsCount = default(int);
			return false;
		}

		private static void SaveCache(HullContactType contactType, [In][IsReadOnly] ref HullSATResultData result, [In][IsReadOnly] ref float3 position1, [In][IsReadOnly] ref quaternion orientation1, [In][IsReadOnly] ref HullShapeData hull1, [In][IsReadOnly] ref float3 position2, [In][IsReadOnly] ref quaternion orientation2, [In][IsReadOnly] ref HullShapeData hull2, out NarrowPhaseContactCacheNative contactCache)
		{
			contactCache = default(NarrowPhaseContactCacheNative);
		}

		private static void SATQueriesTest([In][IsReadOnly] ref float4x4 transformMatrix1, [In][IsReadOnly] ref HullShapeData hull1, [In][IsReadOnly] ref float4x4 transformMatrix2, [In][IsReadOnly] ref HullShapeData hull2, [In][IsReadOnly] ref float4x4 t1to2, [In][IsReadOnly] ref float4x4 t2to1, [In][IsReadOnly] ref Span<SATEdgeCacheData> edgesCache, out HullSATResultData result)
		{
			result = default(HullSATResultData);
		}
	}
}
