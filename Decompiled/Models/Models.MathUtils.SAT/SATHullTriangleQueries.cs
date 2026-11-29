using System;
using Models.Physics.Shapes.Data.Common;
using Models.Physics.Shapes.Data.Hull;
using Unity.Mathematics;

namespace Models.MathUtils.SAT;

public static class SATHullTriangleQueries
{
	public static bool FaceQueryByHull(in HullShapeData hull, in Span<float3> triangleInHullSpace, out HullSATFaceQueryResultData result)
	{
		result = default;
		return false;
	}

	public static bool FaceQueryByTriangle(in HullShapeData hull, in Span<float3> triangleInHullSpace, in PlaneData trianglePlaneInHullSpace, out HullSATFaceQueryResultData result)
	{
		result = default;
		return false;
	}

	public static bool EdgeQuery(in HullShapeData hull, in Span<float3> triangleInHullSpace, in PlaneData trianglePlaneInHullSpace, in Span<bool> triangleEdgeConvexity, out HullSATEdgeQueryResultData result)
	{
		result = default;
		return false;
	}
}
