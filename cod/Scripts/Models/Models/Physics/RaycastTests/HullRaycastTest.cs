using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.Shapes.Data.Hull;

namespace Models.Physics.RaycastTests
{
	public static class HullRaycastTest
	{
		public static bool Raycast([In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, [In][IsReadOnly] ref HullShapeData hull, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance)
		{
			contactPosition = default(Vector3);
			contactNormal = default(Vector3);
			contactDistance = default(float);
			return false;
		}
	}
}
