using System.Numerics;
using Models.Physics.Shapes.Data.Hull;

namespace Models.Physics.RaycastTests;

public static class HullRaycastTest
{
	public static bool Raycast(in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, in Vector3 position, in Quaternion orientation, in HullShapeData hull, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance)
	{
		contactPosition = default;
		contactNormal = default;
		contactDistance = default;
		return false;
	}
}
