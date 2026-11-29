using System.Numerics;

namespace Models.Physics.SphereCastTests;

public static class SegmentSphereCastTest
{
	public static bool SphereCast(in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, in Vector3 segmentA, in Vector3 segmentB, float segmentRadius, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance)
	{
		contactPosition = default;
		contactNormal = default;
		contactDistance = default;
		return false;
	}

	public static bool IsHit(in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, in Vector3 segmentA, in Vector3 segmentB, float segmentRadius)
	{
		return false;
	}

	private static bool Test(in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, in Vector3 segmentA, in Vector3 segmentB, float segmentRadius, bool isHitCheckOnly, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance)
	{
		contactPosition = default;
		contactNormal = default;
		contactDistance = default;
		return false;
	}
}
