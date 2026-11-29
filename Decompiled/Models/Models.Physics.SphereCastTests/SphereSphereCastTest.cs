using System.Numerics;

namespace Models.Physics.SphereCastTests;

public static class SphereSphereCastTest
{
	public static bool SphereCast(in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, in Vector3 position, float radius, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance)
	{
		contactPosition = default;
		contactNormal = default;
		contactDistance = default;
		return false;
	}

	public static bool IsHit(in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, in Vector3 position, float radius)
	{
		return false;
	}

	private static bool Test(in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, in Vector3 position, float radius, bool isHitCheckOnly, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance)
	{
		contactPosition = default;
		contactNormal = default;
		contactDistance = default;
		return false;
	}
}
