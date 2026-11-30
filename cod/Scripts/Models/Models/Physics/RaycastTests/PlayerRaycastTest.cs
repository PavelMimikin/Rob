using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Models.Physics.RaycastTests
{
	public static class PlayerRaycastTest
	{
		public static bool Raycast([In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, [In][IsReadOnly] ref Vector3 position, float length, float radius, out Vector3 contactPosition, out Vector3 contactNormal)
		{
			contactPosition = default(Vector3);
			contactNormal = default(Vector3);
			return false;
		}
	}
}
