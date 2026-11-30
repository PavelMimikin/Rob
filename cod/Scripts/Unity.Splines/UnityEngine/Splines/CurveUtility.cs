using System.Collections.Generic;
using Unity.Collections;
using Unity.Mathematics;

namespace UnityEngine.Splines
{
	public static class CurveUtility
	{
		private struct FrenetFrame
		{
			public float3 origin;

			public float3 tangent;

			public float3 normal;

			public float3 binormal;
		}

		private const int k_NormalsPerCurve = 16;

		private const float k_Epsilon = 0.0001f;

		private static readonly DistanceToInterpolation[] k_DistanceLUT;

		public static float3 EvaluatePosition(BezierCurve curve, float t)
		{
			return default(float3);
		}

		public static float3 EvaluateTangent(BezierCurve curve, float t)
		{
			return default(float3);
		}

		public static float3 EvaluateAcceleration(BezierCurve curve, float t)
		{
			return default(float3);
		}

		public static float EvaluateCurvature(BezierCurve curve, float t)
		{
			return 0f;
		}

		private static float3 DeCasteljau(BezierCurve curve, float t)
		{
			return default(float3);
		}

		public static void Split(BezierCurve curve, float t, out BezierCurve left, out BezierCurve right)
		{
			left = default(BezierCurve);
			right = default(BezierCurve);
		}

		public static float CalculateLength(BezierCurve curve, int resolution = 30)
		{
			return 0f;
		}

		public static void CalculateCurveLengths(BezierCurve curve, DistanceToInterpolation[] lookupTable)
		{
		}

		public static void CalculateCurveLengths(BezierCurve curve, NativeArray<DistanceToInterpolation> lookupTable)
		{
		}

		private static bool Approximately(float a, float b)
		{
			return false;
		}

		public static float ApproximateLength(BezierCurve curve)
		{
			return 0f;
		}

		internal static void EvaluateUpVectors(BezierCurve curve, float3 startUp, float3 endUp, NativeArray<float3> upVectors)
		{
		}

		internal static float3 EvaluateUpVector(BezierCurve curve, float t, float3 startUp, float3 endUp, bool fixEndUpMismatch = true)
		{
			return default(float3);
		}

		private static FrenetFrame GetNextRotationMinimizingFrame(BezierCurve curve, FrenetFrame previousRMFrame, float nextRMFrameT)
		{
			return default(FrenetFrame);
		}

		public static float GetDistanceToInterpolation(BezierCurve curve, float distance)
		{
			return 0f;
		}

		public static float GetDistanceToInterpolation<T>(T lut, float distance) where T : IReadOnlyList<DistanceToInterpolation>
		{
			return 0f;
		}

		public static float3 GetNearestPoint(BezierCurve curve, Ray ray, int resolution = 16)
		{
			return default(float3);
		}

		public static float GetNearestPoint(BezierCurve curve, Ray ray, out float3 position, out float interpolation, int resolution = 16)
		{
			position = default(float3);
			interpolation = default(float);
			return 0f;
		}
	}
}
