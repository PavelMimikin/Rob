using System.Numerics;

namespace Models.Physics.SphereCastTests;

public static class CapsuleSphereCastTest
{
	public static bool SphereCast(in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, in Vector3 position, in Vector3 up, float length, float radius, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance)
	{
		contactPosition = default;
		contactNormal = default;
		contactDistance = default;
		return false;
	}

	public static bool IsHit(in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, in Vector3 position, in Vector3 up, float length, float radius)
	{
		return false;
	}
}
