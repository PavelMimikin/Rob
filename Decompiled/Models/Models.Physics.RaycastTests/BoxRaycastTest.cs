using System.Numerics;

namespace Models.Physics.RaycastTests;

public static class BoxRaycastTest
{
	public static bool Raycast(in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, in Vector3 position, in Quaternion orientation, float width, float height, float length, out Vector3 contactPosition, out Vector3 contactNormal, out float contactTime, out bool contactInside)
	{
		contactPosition = default;
		contactNormal = default;
		contactTime = default;
		contactInside = default;
		return false;
	}

	public static bool RaycastLocalBox(float localFromX, float localFromY, float localFromZ, float localDirectionX, float localDirectionY, float localDirectionZ, float castLength, float width, float height, float length, out float contactNormalX, out float contactNormalY, out float contactNormalZ, out float contactDistance)
	{
		contactNormalX = default;
		contactNormalY = default;
		contactNormalZ = default;
		contactDistance = default;
		return false;
	}
}
