using System.Numerics;
using System.Runtime.CompilerServices;
using Models.MathUtils;

namespace Models.Physics.OverlapsTests;

public static class AABBOverlapsTest
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool Overlaps(float minX1, float minY1, float minZ1, float maxX1, float maxY1, float maxZ1, float minX2, float minY2, float minZ2, float maxX2, float maxY2, float maxZ2)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool Overlaps(float minX1, float minY1, float minZ1, float maxX1, float maxY1, float maxZ1, in Vector3 min2, in Vector3 max2)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool Overlaps(float minX1, float minY1, float minZ1, float maxX1, float maxY1, float maxZ1, in AABB aabb2)
	{
		return false;
	}
}
