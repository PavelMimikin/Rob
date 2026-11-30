using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Models.Physics.SphereCastTests
{
	public static class BoxSphereCastTest
	{
		private static readonly float[] _floatData;

		public static bool SphereCast([In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, float width, float height, float length, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance)
		{
			contactPosition = default(Vector3);
			contactNormal = default(Vector3);
			contactDistance = default(float);
			return false;
		}

		public static bool IsHit([In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, float width, float height, float length)
		{
			return false;
		}

		private static bool Test([In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, float width, float height, float length, bool isHitCheckOnly, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance)
		{
			contactPosition = default(Vector3);
			contactNormal = default(Vector3);
			contactDistance = default(float);
			return false;
		}
	}
}
