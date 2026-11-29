using Unity.Mathematics;

namespace UnityEngine.Splines;

public static class SplineMath
{
	public static float RayLineParameter(float3 ro, float3 rd, float3 lineOrigin, float3 lineDir)
	{
		return 0f;
	}

	public static float3 RayLineDistance(float3 ro, float3 rd, float3 a, float3 b)
	{
		return default;
	}

	public static (float3, float3) RayLineNearestPoint(float3 ro, float3 rd, float3 a, float3 b)
	{
		return default;
	}

	public static (float3, float3) RayLineNearestPoint(float3 ro, float3 rd, float3 a, float3 b, out float rayParam, out float lineParam)
	{
		rayParam = default;
		lineParam = default;
		return default;
	}

	public static float3 PointLineNearestPoint(float3 p, float3 a, float3 b, out float lineParam)
	{
		lineParam = default;
		return default;
	}

	public static float DistancePointLine(float3 p, float3 a, float3 b)
	{
		return 0f;
	}

	internal static float GetUnitCircleTangentLength()
	{
		return 0f;
	}
}
