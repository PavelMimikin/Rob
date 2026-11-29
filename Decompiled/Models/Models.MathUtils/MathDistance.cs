using System.Numerics;
using Unity.Mathematics;

namespace Models.MathUtils;

public static class MathDistance
{
	public static Vector3 ClosestPointOnSegment(in Vector3 point, in Vector3 a, in Vector3 b)
	{
		return default;
	}

	public static float3 ClosestPointOnSegment(in float3 point, in float3 a, in float3 b)
	{
		return default;
	}

	public static Vector3 ClosestPointOnLine(in Vector3 point, in Vector3 a, in Vector3 b)
	{
		return default;
	}

	public static float3 ClosestPointOnLine(in float3 point, in float3 a, in float3 b)
	{
		return default;
	}

	public static Vector3 ClosestPointOnTriangle(in Vector3 point, in Vector3 a, in Vector3 b, in Vector3 c)
	{
		return default;
	}

	public static void ClosestPointsSegmentVsSegment(in Vector3 a, in Vector3 b, in Vector3 c, in Vector3 d, float eps, out Vector3 closestPoint1, out Vector3 closestPoint2)
	{
		closestPoint1 = default;
		closestPoint2 = default;
	}

	public static void ClosestPointsSegmentVsSegment(in float3 a, in float3 b, in float3 c, in float3 d, float eps, out float3 closestPoint1, out float3 closestPoint2)
	{
		closestPoint1 = default;
		closestPoint2 = default;
	}

	public static void ClosestPointsLineVsLine(in Vector3 a, in Vector3 b, in Vector3 c, in Vector3 d, float eps, out Vector3 closestPoint1, out Vector3 closestPoint2)
	{
		closestPoint1 = default;
		closestPoint2 = default;
	}

	public static void ClosestPointsTimeLineVsLine(float[] pa, float[] u, float[] pb, float[] v, float eps, out float t1, out float t2)
	{
		t1 = default;
		t2 = default;
	}

	public static void ClosestPointsTimeLineVsLine(in Vector3 pa, in Vector3 u, in Vector3 pb, in Vector3 v, float eps, out float t1, out float t2)
	{
		t1 = default;
		t2 = default;
	}
}
