using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.MathUtils;

namespace Models.Physics.RaycastTests
{
	public static class AABBRaycastTest
	{
		public static bool Raycast([In][IsReadOnly] ref AABB aabb, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength)
		{
			return false;
		}

		public static bool Raycast(float minX, float minY, float minZ, float maxX, float maxY, float maxZ, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength)
		{
			return false;
		}
	}
}
