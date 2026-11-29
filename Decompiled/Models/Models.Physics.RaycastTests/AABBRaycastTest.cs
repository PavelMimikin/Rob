using System.Numerics;
using Models.MathUtils;

namespace Models.Physics.RaycastTests;

public static class AABBRaycastTest
{
	public static bool Raycast(in AABB aabb, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength)
	{
		return false;
	}

	public static bool Raycast(float minX, float minY, float minZ, float maxX, float maxY, float maxZ, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength)
	{
		return false;
	}
}
