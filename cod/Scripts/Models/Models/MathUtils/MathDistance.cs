using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Unity.Mathematics;

namespace Models.MathUtils
{
	public static class MathDistance
	{
		public static Vector3 ClosestPointOnSegment([In][IsReadOnly] ref Vector3 point, [In][IsReadOnly] ref Vector3 a, [In][IsReadOnly] ref Vector3 b)
		{
			return default(Vector3);
		}

		public static float3 ClosestPointOnSegment([In][IsReadOnly] ref float3 point, [In][IsReadOnly] ref float3 a, [In][IsReadOnly] ref float3 b)
		{
			return default(float3);
		}

		public static Vector3 ClosestPointOnLine([In][IsReadOnly] ref Vector3 point, [In][IsReadOnly] ref Vector3 a, [In][IsReadOnly] ref Vector3 b)
		{
			return default(Vector3);
		}

		public static float3 ClosestPointOnLine([In][IsReadOnly] ref float3 point, [In][IsReadOnly] ref float3 a, [In][IsReadOnly] ref float3 b)
		{
			return default(float3);
		}

		public static Vector3 ClosestPointOnTriangle([In][IsReadOnly] ref Vector3 point, [In][IsReadOnly] ref Vector3 a, [In][IsReadOnly] ref Vector3 b, [In][IsReadOnly] ref Vector3 c)
		{
			return default(Vector3);
		}

		public static void ClosestPointsSegmentVsSegment([In][IsReadOnly] ref Vector3 a, [In][IsReadOnly] ref Vector3 b, [In][IsReadOnly] ref Vector3 c, [In][IsReadOnly] ref Vector3 d, float eps, out Vector3 closestPoint1, out Vector3 closestPoint2)
		{
			closestPoint1 = default(Vector3);
			closestPoint2 = default(Vector3);
		}

		public static void ClosestPointsSegmentVsSegment([In][IsReadOnly] ref float3 a, [In][IsReadOnly] ref float3 b, [In][IsReadOnly] ref float3 c, [In][IsReadOnly] ref float3 d, float eps, out float3 closestPoint1, out float3 closestPoint2)
		{
			closestPoint1 = default(float3);
			closestPoint2 = default(float3);
		}

		public static void ClosestPointsLineVsLine([In][IsReadOnly] ref Vector3 a, [In][IsReadOnly] ref Vector3 b, [In][IsReadOnly] ref Vector3 c, [In][IsReadOnly] ref Vector3 d, float eps, out Vector3 closestPoint1, out Vector3 closestPoint2)
		{
			closestPoint1 = default(Vector3);
			closestPoint2 = default(Vector3);
		}

		public static void ClosestPointsTimeLineVsLine(float[] pa, float[] u, float[] pb, float[] v, float eps, out float t1, out float t2)
		{
			t1 = default(float);
			t2 = default(float);
		}

		public static void ClosestPointsTimeLineVsLine([In][IsReadOnly] ref Vector3 pa, [In][IsReadOnly] ref Vector3 u, [In][IsReadOnly] ref Vector3 pb, [In][IsReadOnly] ref Vector3 v, float eps, out float t1, out float t2)
		{
			t1 = default(float);
			t2 = default(float);
		}
	}
}
