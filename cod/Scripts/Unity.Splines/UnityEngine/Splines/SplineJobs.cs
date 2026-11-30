using Unity.Collections;
using Unity.Mathematics;

namespace UnityEngine.Splines
{
	public static class SplineJobs
	{
		public static void EvaluatePosition<T>(T spline, NativeArray<float3> positions) where T : ISpline
		{
		}

		public static void EvaluatePosition(NativeSpline spline, NativeArray<float3> positions)
		{
		}

		public static void EvaluatePositionTangentNormal<T>(T spline, NativeArray<float3> positions, NativeArray<float3> tangents, NativeArray<float3> normals) where T : ISpline
		{
		}

		public static void EvaluatePositionTangentNormal(NativeSpline spline, NativeArray<float3> positions, NativeArray<float3> tangents, NativeArray<float3> normals)
		{
		}
	}
}
