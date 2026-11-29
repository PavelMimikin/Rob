using System;
using System.Numerics;
using Models.HitBox.Data;
using Models.HitBox.Data.Shapes;
using Models.MathUtils;

namespace Models.HitBox.Intersections;

public static class HitBoxSphereIntersectionTests
{
	public static bool TestHitBox(HitBoxesData data, in Vector3 sphereCenter, float sphereRadius, int hitBoxId, Func<int, bool> hitTypeFilter, out byte contactSurfaceType)
	{
		contactSurfaceType = default;
		return false;
	}

	private static bool TestHitBoxPart(HitBoxShapesData shapesData, in Vector3 sphereCenter, float sphereRadius, in AABB sphereAABB, HitBoxShapeType shapeType, int shapeId)
	{
		return false;
	}
}
