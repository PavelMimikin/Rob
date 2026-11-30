using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.Shapes.Data.Hull;
using Unity.Collections;

namespace Models.Physics.SphereCastTests
{
	public static class HullSphereCastTest
	{
		private static NativeHashSet<int> _edgesForPass2;

		public static bool SphereCast([In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, [In][IsReadOnly] ref HullShapeData hull, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance)
		{
			contactPosition = default(Vector3);
			contactNormal = default(Vector3);
			contactDistance = default(float);
			return false;
		}

		public static bool IsHit([In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, [In][IsReadOnly] ref HullShapeData hull)
		{
			return false;
		}

		private static bool Test([In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, [In][IsReadOnly] ref HullShapeData hull, bool isHitCheckOnly, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance)
		{
			contactPosition = default(Vector3);
			contactNormal = default(Vector3);
			contactDistance = default(float);
			return false;
		}
	}
}
