using System.Numerics;

namespace Models.Physics.RaycastTests;

public static class TriangleRaycastTest
{
	private const float _eps = 0.0001f;

	public static bool Raycast(in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, in Vector3 a, in Vector3 b, in Vector3 c, out Vector3 contactPosition, out Vector3 contactNormal)
	{
		contactPosition = default;
		contactNormal = default;
		return false;
	}
}
