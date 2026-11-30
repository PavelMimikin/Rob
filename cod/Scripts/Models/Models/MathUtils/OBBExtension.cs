using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Models.MathUtils
{
	public static class OBBExtension
	{
		public static bool Intersects([In][IsReadOnly] ref OBB obb1, [In][IsReadOnly] ref OBB obb2)
		{
			return false;
		}

		public static AABB CalculateRegionAabb(IReadOnlyList<OBB> region)
		{
			return default(AABB);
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
			return default(OBB);
		}

		public static OBB CalculateTriangleOBB([In][IsReadOnly] ref Vector3 a, [In][IsReadOnly] ref Vector3 b, [In][IsReadOnly] ref Vector3 c, float thickness = 0.01f)
		{
			return default(OBB);
		}
	}
}
