using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.Shapes.Data.Common;
using Models.Physics.Shapes.Data.Hull;
using Unity.Mathematics;

namespace Models.MathUtils.SAT
{
	public static class SATHullTriangleQueries
	{
		public static bool FaceQueryByHull([In][IsReadOnly] ref HullShapeData hull, [In][IsReadOnly] ref Span<float3> triangleInHullSpace, out HullSATFaceQueryResultData result)
		{
			result = default(HullSATFaceQueryResultData);
			return false;
		}

		public static bool FaceQueryByTriangle([In][IsReadOnly] ref HullShapeData hull, [In][IsReadOnly] ref Span<float3> triangleInHullSpace, [In][IsReadOnly] ref PlaneData trianglePlaneInHullSpace, out HullSATFaceQueryResultData result)
		{
			result = default(HullSATFaceQueryResultData);
			return false;
		}

		public static bool EdgeQuery([In][IsReadOnly] ref HullShapeData hull, [In][IsReadOnly] ref Span<float3> triangleInHullSpace, [In][IsReadOnly] ref PlaneData trianglePlaneInHullSpace, [In][IsReadOnly] ref Span<bool> triangleEdgeConvexity, out HullSATEdgeQueryResultData result)
		{
			result = default(HullSATEdgeQueryResultData);
			return false;
		}
	}
}
