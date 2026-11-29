using System.Collections.Generic;
using System.Numerics;

namespace Models.MathUtils;

public static class OBBExtension
{
	public static bool Intersects(in OBB obb1, in OBB obb2)
	{
		return false;
	}

	public static AABB CalculateRegionAabb(IReadOnlyList<OBB> region)
	{
		return default;
	}

	public static bool IsPointInsideRegion(IReadOnlyList<OBB> region, Vector3 point)
	{
		return false;
	}

	public static IReadOnlyList<OBB> Transform(this IReadOnlyList<OBB> obbs, Vector3 worldPosition, Quaternion worldOrientation)
	{
		return null;
	}

	public static OBB Transform(this OBB obb, Vector3 worldPosition, Quaternion worldOrientation)
	{
		return default;
	}

	public static OBB CalculateTriangleOBB(in Vector3 a, in Vector3 b, in Vector3 c, float thickness = 0.01f)
	{
		return default;
	}
}
