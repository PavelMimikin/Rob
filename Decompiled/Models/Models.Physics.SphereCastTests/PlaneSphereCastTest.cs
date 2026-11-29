using System.Numerics;

namespace Models.Physics.SphereCastTests;

public static class PlaneSphereCastTest
{
	public static bool SphereCast(in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, in Vector3 planePoint, in Vector3 planeNormal, out Vector3 contactPosition, out float contactDistance)
	{
		contactPosition = default;
		contactDistance = default;
		return false;
	}

	public static bool IsHit(in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, in Vector3 planePoint, in Vector3 planeNormal)
	{
		return false;
	}

	private static bool Test(in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, in Vector3 planePoint, in Vector3 planeNormal, bool isHitCheckOnly, out Vector3 contactPosition, out float contactDistance)
	{
		contactPosition = default;
		contactDistance = default;
		return false;
	}
}
