using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Models.Physics.RaycastTests
{
	public static class BoxRaycastTest
	{
		public static bool Raycast([In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, float width, float height, float length, out Vector3 contactPosition, out Vector3 contactNormal, out float contactTime, out bool contactInside)
		{
			contactPosition = default(Vector3);
			contactNormal = default(Vector3);
			contactTime = default(float);
			contactInside = default(bool);
			return false;
		}

		public static bool RaycastLocalBox(float localFromX, float localFromY, float localFromZ, float localDirectionX, float localDirectionY, float localDirectionZ, float castLength, float width, float height, float length, out float contactNormalX, out float contactNormalY, out float contactNormalZ, out float contactDistance)
		{
			contactNormalX = default(float);
			contactNormalY = default(float);
			contactNormalZ = default(float);
			contactDistance = default(float);
			return false;
		}
	}
}
