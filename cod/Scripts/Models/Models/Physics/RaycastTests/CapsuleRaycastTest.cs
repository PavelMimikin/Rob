using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Unity.Mathematics;

namespace Models.Physics.RaycastTests
{
	public static class CapsuleRaycastTest
	{
		public static bool Raycast([In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Vector3 up, float length, float radius, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance)
		{
			contactPosition = default(Vector3);
			contactNormal = default(Vector3);
			contactDistance = default(float);
			return false;
		}

		public static bool IsHit([In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Vector3 up, float length, float radius)
		{
			return false;
		}

		public static bool Raycast([In][IsReadOnly] ref float3 rayFrom, [In][IsReadOnly] ref float3 rayDirection, float rayLength, [In][IsReadOnly] ref float3 position, [In][IsReadOnly] ref float3 up, float length, float radius, out float3 contactPosition, out float3 contactNormal, out float contactDistance)
		{
			contactPosition = default(float3);
			contactNormal = default(float3);
			contactDistance = default(float);
			return false;
		}

		public static bool IsHit([In][IsReadOnly] ref float3 rayFrom, [In][IsReadOnly] ref float3 rayDirection, float rayLength, [In][IsReadOnly] ref float3 position, [In][IsReadOnly] ref float3 up, float length, float radius)
		{
			return false;
		}

		private static bool Test([In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Vector3 up, float length, float radius, bool isHitCheckOnly, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance)
		{
			contactPosition = default(Vector3);
			contactNormal = default(Vector3);
			contactDistance = default(float);
			return false;
		}
	}
}
