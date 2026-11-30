using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Models.Physics.RaycastTests
{
	public static class TriangleRaycastTest
	{
		private const float _eps = 0.0001f;

		public static bool Raycast([In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, [In][IsReadOnly] ref Vector3 a, [In][IsReadOnly] ref Vector3 b, [In][IsReadOnly] ref Vector3 c, out Vector3 contactPosition, out Vector3 contactNormal)
		{
			contactPosition = default(Vector3);
			contactNormal = default(Vector3);
			return false;
		}
	}
}
