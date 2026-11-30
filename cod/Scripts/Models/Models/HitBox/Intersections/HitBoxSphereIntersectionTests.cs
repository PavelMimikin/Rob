using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.HitBox.Data;
using Models.HitBox.Data.Shapes;
using Models.MathUtils;

namespace Models.HitBox.Intersections
{
	public static class HitBoxSphereIntersectionTests
	{
		public static bool TestHitBox(HitBoxesData data, [In][IsReadOnly] ref Vector3 sphereCenter, float sphereRadius, int hitBoxId, Func<int, bool> hitTypeFilter, out byte contactSurfaceType)
		{
			contactSurfaceType = default(byte);
			return false;
		}

		private static bool TestHitBoxPart(HitBoxShapesData shapesData, [In][IsReadOnly] ref Vector3 sphereCenter, float sphereRadius, [In][IsReadOnly] ref AABB sphereAABB, HitBoxShapeType shapeType, int shapeId)
		{
			return false;
		}
	}
}
