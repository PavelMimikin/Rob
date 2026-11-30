using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Mathematics;

namespace UnityEngine.Splines
{
	public static class SplineUtility
	{
		private struct Segment
		{
			public float start;

			public float length;

			public Segment(float start, float length)
			{
				this.start = 0f;
				this.length = 0f;
			}
		}

		private const int k_SubdivisionCountMin = 6;

		private const int k_SubdivisionCountMax = 1024;

		public const float DefaultTension = 1f / 3f;

		public const float CatmullRomTension = 0.5f;

		public const int PickResolutionMin = 2;

		public const int PickResolutionDefault = 4;

		public const int PickResolutionMax = 64;

		public const int DrawResolutionDefault = 10;

		public static bool Evaluate<T>(this T spline, float t, out float3 position, out float3 tangent, out float3 upVector) where T : ISpline
		{
			position = default(float3);
			tangent = default(float3);
			upVector = default(float3);
			return false;
		}

		public static bool EvaluateNurbs(float t, List<float3> controlPoints, List<double> knotVector, int order, out float3 position)
		{
			position = default(float3);
			return false;
		}

		private static float[] GetNurbsBasisFunctions(int degree, float t, List<double> knotVector, int span)
		{
			return null;
		}

		public static float3 EvaluatePosition<T>(this T spline, float t) where T : ISpline
		{
			return default(float3);
		}

		public static float3 EvaluateTangent<T>(this T spline, float t) where T : ISpline
		{
			return default(float3);
		}

		public static float3 EvaluateUpVector<T>(this T spline, float t) where T : ISpline
		{
			return default(float3);
		}

		public static float3 CalculateUpVector<T>(this T spline, float t) where T : ISpline
		{
			return default(float3);
		}

		internal static float3 CalculateUpVector<T>(this T spline, int curveIndex, float curveT) where T : ISpline
		{
			return default(float3);
		}

		internal static void EvaluateUpVectorsForCurve<T>(this T spline, int curveIndex, NativeArray<float3> upVectors) where T : ISpline
		{
		}

		internal static void EvaluateUpVectorsForCurve<T>(this T spline, int curveIndex, float3[] upVectors) where T : ISpline
		{
		}

		public static float3 EvaluateAcceleration<T>(this T spline, float t) where T : ISpline
		{
			return default(float3);
		}

		public static float EvaluateCurvature<T>(this T spline, float t) where T : ISpline
		{
			return 0f;
		}

		public static float3 EvaluateCurvatureCenter<T>(this T spline, float t) where T : ISpline
		{
			return default(float3);
		}

		public static int SplineToCurveT<T>(this T spline, float splineT, out float curveT) where T : ISpline
		{
			curveT = default(float);
			return 0;
		}

		private static int SplineToCurveT<T>(this T spline, float splineT, out float curveT, bool useLUT) where T : ISpline
		{
			curveT = default(float);
			return 0;
		}

		public static float CurveToSplineT<T>(this T spline, float curve) where T : ISpline
		{
			return 0f;
		}

		public static float CalculateLength<T>(this T spline, float4x4 transform) where T : ISpline
		{
			return 0f;
		}

		public static int GetCurveCount<T>(this T spline) where T : ISpline
		{
			return 0;
		}

		public static Bounds GetBounds<T>(this T spline) where T : ISpline
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Bounds);
		}

		public static Bounds GetBounds<T>(this T spline, float4x4 transform) where T : ISpline
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Bounds);
		}

		[Obsolete("Use GetSubdivisionCount instead.", false)]
		public static int GetSegmentCount(float length, int resolution)
		{
			return 0;
		}

		public static int GetSubdivisionCount(float length, int resolution)
		{
			return 0;
		}

		private static Segment GetNearestPoint<T>(T spline, float3 ro, float3 rd, Segment range, out float distance, out float3 nearest, out float time, int segments) where T : ISpline
		{
			distance = default(float);
			nearest = default(float3);
			time = default(float);
			return default(Segment);
		}

		private static Segment GetNearestPoint<T>(T spline, float3 point, Segment range, out float distance, out float3 nearest, out float time, int segments) where T : ISpline
		{
			distance = default(float);
			nearest = default(float3);
			time = default(float);
			return default(Segment);
		}

		public static float GetNearestPoint<T>(T spline, Ray ray, out float3 nearest, out float t, int resolution = 4, int iterations = 2) where T : ISpline
		{
			nearest = default(float3);
			t = default(float);
			return 0f;
		}

		public static float GetNearestPoint<T>(T spline, float3 point, out float3 nearest, out float t, int resolution = 4, int iterations = 2) where T : ISpline
		{
			nearest = default(float3);
			t = default(float);
			return 0f;
		}

		public static float3 GetPointAtLinearDistance<T>(this T spline, float fromT, float relativeDistance, out float resultPointT) where T : ISpline
		{
			resultPointT = default(float);
			return default(float3);
		}

		public static float ConvertIndexUnit<T>(this T spline, float t, PathIndexUnit targetPathUnit) where T : ISpline
		{
			return 0f;
		}

		public static float ConvertIndexUnit<T>(this T spline, float value, PathIndexUnit fromPathUnit, PathIndexUnit targetPathUnit) where T : ISpline
		{
			return 0f;
		}

		private static float ConvertNormalizedIndexUnit<T>(T spline, float t, PathIndexUnit targetPathUnit) where T : ISpline
		{
			return 0f;
		}

		private static float WrapInterpolation(float t, bool closed)
		{
			return 0f;
		}

		public static float GetNormalizedInterpolation<T>(T spline, float t, PathIndexUnit originalPathUnit) where T : ISpline
		{
			return 0f;
		}

		public static int PreviousIndex<T>(this T spline, int index) where T : ISpline
		{
			return 0;
		}

		public static int NextIndex<T>(this T spline, int index) where T : ISpline
		{
			return 0;
		}

		public static BezierKnot Previous<T>(this T spline, int index) where T : ISpline
		{
			return default(BezierKnot);
		}

		public static BezierKnot Next<T>(this T spline, int index) where T : ISpline
		{
			return default(BezierKnot);
		}

		internal static int PreviousIndex(int index, int count, bool wrap)
		{
			return 0;
		}

		internal static int NextIndex(int index, int count, bool wrap)
		{
			return 0;
		}

		internal static float3 GetExplicitLinearTangent(float3 point, float3 to)
		{
			return default(float3);
		}

		internal static float3 GetExplicitLinearTangent(BezierKnot from, BezierKnot to)
		{
			return default(float3);
		}

		public static float3 GetCatmullRomTangent(float3 previous, float3 next)
		{
			return default(float3);
		}

		public static float3 GetAutoSmoothTangent(float3 previous, float3 next, float tension = 1f / 3f)
		{
			return default(float3);
		}

		public static float3 GetAutoSmoothTangent(float3 previous, float3 current, float3 next, float tension = 1f / 3f)
		{
			return default(float3);
		}

		private static float3 GetUniformAutoSmoothTangent(float3 previous, float3 next, float tension)
		{
			return default(float3);
		}

		public static BezierKnot GetAutoSmoothKnot(float3 position, float3 previous, float3 next)
		{
			return default(BezierKnot);
		}

		public static BezierKnot GetAutoSmoothKnot(float3 position, float3 previous, float3 next, float3 normal)
		{
			return default(BezierKnot);
		}

		public static BezierKnot GetAutoSmoothKnot(float3 position, float3 previous, float3 next, float3 normal, float tension = 1f / 3f)
		{
			return default(BezierKnot);
		}

		internal static quaternion GetKnotRotation(float3 tangent, float3 normal)
		{
			return default(quaternion);
		}

		public static void SetPivot(SplineContainer container, Vector3 position)
		{
		}

		public static bool FitSplineToPoints(List<float3> points, float errorThreshold, bool closed, out Spline spline)
		{
			spline = null;
			return false;
		}

		private static bool FitSplineToPointsStepInternal(IReadOnlyList<float3> allPoints, int rangeStart, int rangeEnd, float3 leftTangent, float3 rightTangent, float errorThreshold, bool closed, bool splineClosed, out Spline spline)
		{
			spline = null;
			return false;
		}

		private static float3 CalculatePreferredNormalForDirection(float3 splineDirection)
		{
			return default(float3);
		}

		private static float3 CalculateCenterTangent(float3 prevPoint, float3 centerPoint, float3 nextPoint)
		{
			return default(float3);
		}

		private static float3 Bernstein(float t, float3[] bezier, int degree)
		{
			return default(float3);
		}

		private static Spline GenerateSplineFromTValues(IReadOnlyList<float3> allPoints, int rangeStart, int rangeEnd, bool closed, float[] tValues, float3 leftTangent, float3 rightTangent)
		{
			return null;
		}

		private static ValueTuple<float, int> ComputeMaxError(IReadOnlyList<float3> allPoints, int rangeStart, int rangeEnd, float3[] positions, float errorThreshold, bool splineClosed)
		{
			return default(ValueTuple<float, int>);
		}

		public static Spline AddSpline<T>(this T container) where T : ISplineContainer
		{
			return null;
		}

		public static void AddSpline<T>(this T container, Spline spline) where T : ISplineContainer
		{
		}

		public static bool RemoveSplineAt<T>(this T container, int splineIndex) where T : ISplineContainer
		{
			return false;
		}

		public static bool RemoveSpline<T>(this T container, Spline spline) where T : ISplineContainer
		{
			return false;
		}

		public static bool ReorderSpline<T>(this T container, int previousSplineIndex, int newSplineIndex) where T : ISplineContainer
		{
			return false;
		}

		internal static bool IsIndexValid<T>(T container, SplineKnotIndex index) where T : ISplineContainer
		{
			return false;
		}

		public static void SetLinkedKnotPosition<T>(this T container, SplineKnotIndex index) where T : ISplineContainer
		{
		}

		public static void LinkKnots<T>(this T container, SplineKnotIndex knotA, SplineKnotIndex knotB) where T : ISplineContainer
		{
		}

		public static void UnlinkKnots<T>(this T container, IReadOnlyList<SplineKnotIndex> knots) where T : ISplineContainer
		{
		}

		public static bool AreKnotLinked(this ISplineContainer container, SplineKnotIndex knotA, SplineKnotIndex knotB)
		{
			return false;
		}

		public static void CopyKnotLinks<T>(this T container, int srcSplineIndex, int destSplineIndex) where T : ISplineContainer
		{
		}

		public static List<float3> ReducePoints<T>(T line, float epsilon = 0.15f) where T : IList<float3>
		{
			return null;
		}

		public static void ReducePoints<T>(T line, List<float3> results, float epsilon = 0.15f) where T : IList<float3>
		{
		}

		internal static bool AreTangentsModifiable(TangentMode mode)
		{
			return false;
		}

		public static void ReverseFlow(this ISplineContainer container, int splineIndex)
		{
		}

		public static void ReverseFlow(SplineInfo splineInfo)
		{
		}

		public static void ReverseFlow(Spline spline)
		{
		}

		public static SplineKnotIndex JoinSplinesOnKnots(this ISplineContainer container, SplineKnotIndex mainKnot, SplineKnotIndex otherKnot)
		{
			return default(SplineKnotIndex);
		}

		internal static SplineKnotIndex DuplicateKnot(this ISplineContainer container, SplineKnotIndex originalKnot, int targetIndex)
		{
			return default(SplineKnotIndex);
		}

		public static void DuplicateSpline(this ISplineContainer container, SplineKnotIndex fromKnot, SplineKnotIndex toKnot, out int newSplineIndex)
		{
			newSplineIndex = default(int);
		}

		public static SplineKnotIndex SplitSplineOnKnot(this ISplineContainer container, SplineKnotIndex knotInfo)
		{
			return default(SplineKnotIndex);
		}
	}
}
