using System.Numerics;
using System.Runtime.CompilerServices;

namespace Models.MathUtils;

public static class AABBExtension
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static AABB CalculateBoxAABB(in Vector3 position, in Quaternion orientation, float width, float height, float length)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void CalculateBoxAABB(in Vector3 position, in Quaternion orientation, float width, float height, float length, out float minX, out float minY, out float minZ, out float maxX, out float maxY, out float maxZ)
	{
		minX = default;
		minY = default;
		minZ = default;
		maxX = default;
		maxY = default;
		maxZ = default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static AABB CalculateFromOBB(in OBB obb)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static AABB CalculateCapsuleAABB(in Vector3 position, in Quaternion orientation, float length, float radius)
	{
		return default;
	}
}
