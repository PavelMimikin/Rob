using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.MathUtils;

namespace Models.Physics.OverlapsTests
{
	public static class AABBOverlapsTest
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool Overlaps(float minX1, float minY1, float minZ1, float maxX1, float maxY1, float maxZ1, float minX2, float minY2, float minZ2, float maxX2, float maxY2, float maxZ2)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool Overlaps(float minX1, float minY1, float minZ1, float maxX1, float maxY1, float maxZ1, [In][IsReadOnly] ref Vector3 min2, [In][IsReadOnly] ref Vector3 max2)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool Overlaps(float minX1, float minY1, float minZ1, float maxX1, float maxY1, float maxZ1, [In][IsReadOnly] ref AABB aabb2)
		{
			return false;
		}
	}
}
