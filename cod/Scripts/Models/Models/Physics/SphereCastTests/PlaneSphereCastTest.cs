using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Models.Physics.SphereCastTests
{
	public static class PlaneSphereCastTest
	{
		public static bool SphereCast([In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, [In][IsReadOnly] ref Vector3 planePoint, [In][IsReadOnly] ref Vector3 planeNormal, out Vector3 contactPosition, out float contactDistance)
		{
			contactPosition = default(Vector3);
			contactDistance = default(float);
			return false;
		}

		public static bool IsHit([In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, [In][IsReadOnly] ref Vector3 planePoint, [In][IsReadOnly] ref Vector3 planeNormal)
		{
			return false;
		}

		private static bool Test([In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, [In][IsReadOnly] ref Vector3 planePoint, [In][IsReadOnly] ref Vector3 planeNormal, bool isHitCheckOnly, out Vector3 contactPosition, out float contactDistance)
		{
			contactPosition = default(Vector3);
			contactDistance = default(float);
			return false;
		}
	}
}
