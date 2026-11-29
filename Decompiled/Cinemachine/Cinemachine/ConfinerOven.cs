using System.Collections.Generic;
using UnityEngine;

namespace Cinemachine;

internal class ConfinerOven
{
	public class BakedSolution
	{
		private float m_FrustumSizeIntSpace;

		private readonly AspectStretcher m_AspectStretcher;

		private readonly bool m_HasBones;

		private readonly double m_SqrPolygonDiagonal;

		private List<List<ClipperLib.IntPoint>> m_OriginalPolygon;

		private List<List<ClipperLib.IntPoint>> m_Solution;

		private const double k_ClipperEpsilon = 1000.0;

		public BakedSolution(float aspectRatio, float frustumHeight, bool hasBones, Rect polygonBounds, List<List<ClipperLib.IntPoint>> originalPolygon, List<List<ClipperLib.IntPoint>> solution)
		{
		}

		public bool IsValid()
		{
			return false;
		}

		public Vector2 ConfinePoint(in Vector2 pointToConfine)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}

		private static int FindIntersection(in ClipperLib.IntPoint p1, in ClipperLib.IntPoint p2, in ClipperLib.IntPoint p3, in ClipperLib.IntPoint p4)
		{
			return 0;
		}
	}

	private readonly struct AspectStretcher
	{
		private readonly float m_InverseAspect = 0f;

		private readonly float m_CenterX = 0f;

		public float Aspect { get; } = 0f;

		public AspectStretcher(float aspect, float centerX)
		{
		}

		public Vector2 Stretch(Vector2 p)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}

		public Vector2 Unstretch(Vector2 p)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	private struct PolygonSolution
	{
		public List<List<ClipperLib.IntPoint>> polygons;

		public float frustumHeight;

		public bool IsNull => false;

		public bool StateChanged(in List<List<ClipperLib.IntPoint>> paths)
		{
			return false;
		}
	}

	public enum BakingState
	{
		BAKING,
		BAKED,
		TIMEOUT
	}

	private struct BakingStateCache
	{
		public ClipperLib.ClipperOffset offsetter;

		public List<PolygonSolution> solutions;

		public PolygonSolution rightCandidate;

		public PolygonSolution leftCandidate;

		public List<List<ClipperLib.IntPoint>> maxCandidate;

		public float stepSize;

		public float maxFrustumHeight;

		public float userSetMaxFrustumHeight;

		public float theoriticalMaxFrustumHeight;

		public float currentFrustumHeight;

		public float bakeTime;
	}

	private float m_MinFrustumHeightWithBones;

	private float m_SkeletonPadding;

	private List<List<ClipperLib.IntPoint>> m_OriginalPolygon;

	private ClipperLib.IntPoint m_MidPoint;

	private List<List<ClipperLib.IntPoint>> m_Skeleton;

	private const long k_FloatToIntScaler = 100000L;

	private const float k_IntToFloatScaler = 1E-05f;

	private const float k_MinStepSize = 0.0005f;

	private Rect m_PolygonRect;

	private AspectStretcher m_AspectStretcher;

	private float m_MaxComputationTimeForFullSkeletonBakeInSeconds;

	public float bakeProgress;

	private BakingStateCache m_Cache;

	public BakingState State { get; private set; }

	public ConfinerOven(in List<List<Vector2>> inputPath, in float aspectRatio, float maxFrustumHeight, float skeletonPadding)
	{
	}

	public BakedSolution GetBakedSolution(float frustumHeight)
	{
		return null;
	}

	private void Initialize(in List<List<Vector2>> inputPath, in float aspectRatio, float maxFrustumHeight, float skeletonPadding)
	{
	}

	public void BakeConfiner(float maxComputationTimePerFrameInSeconds)
	{
	}
}
