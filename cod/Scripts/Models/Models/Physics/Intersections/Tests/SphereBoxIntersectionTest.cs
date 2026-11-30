using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Models.Physics.Intersections.Tests
{
	public static class SphereBoxIntersectionTest
	{
		public static bool Test([In][IsReadOnly] ref Vector3 sphereCenter, float sphereRadius, [In][IsReadOnly] ref Vector3 boxPosition, [In][IsReadOnly] ref Quaternion boxOrientation, float boxWidth, float boxHeight, float boxLength)
		{
			return false;
		}
	}
}
