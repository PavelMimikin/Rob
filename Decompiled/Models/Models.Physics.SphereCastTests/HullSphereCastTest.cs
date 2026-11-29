using System.Numerics;
using Models.Physics.Shapes.Data.Hull;
using Unity.Collections;

namespace Models.Physics.SphereCastTests;

public static class HullSphereCastTest
{
	private static NativeHashSet<int> _edgesForPass2;

	public static bool SphereCast(in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, in Vector3 position, in Quaternion orientation, in HullShapeData hull, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance)
	{
		contactPosition = default;
		contactNormal = default;
		contactDistance = default;
		return false;
	}

	public static bool IsHit(in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, in Vector3 position, in Quaternion orientation, in HullShapeData hull)
	{
		return false;
	}

	private static bool Test(in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, in Vector3 position, in Quaternion orientation, in HullShapeData hull, bool isHitCheckOnly, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance)
	{
		contactPosition = default;
		contactNormal = default;
		contactDistance = default;
		return false;
	}
}
