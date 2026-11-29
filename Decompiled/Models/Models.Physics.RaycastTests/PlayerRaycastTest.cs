using System.Numerics;

namespace Models.Physics.RaycastTests;

public static class PlayerRaycastTest
{
	public static bool Raycast(in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, in Vector3 position, float length, float radius, out Vector3 contactPosition, out Vector3 contactNormal)
	{
		contactPosition = default;
		contactNormal = default;
		return false;
	}
}
