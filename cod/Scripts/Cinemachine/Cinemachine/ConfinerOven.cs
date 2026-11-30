using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Cinemachine
{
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

			public Vector2 ConfinePoint([In][IsReadOnly] ref Vector2 pointToConfine)
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector2);
			}

			private static int FindIntersection([In][IsReadOnly] ref ClipperLib.IntPoint p1, [In][IsReadOnly] ref ClipperLib.IntPoint p2, [In][IsReadOnly] ref ClipperLib.IntPoint p3, [In][IsReadOnly] ref ClipperLib.IntPoint p4)
			{
				return 0;
			}
		}

		[IsReadOnly]
		private struct AspectStretcher
		{
			[CompilerGenerated]
			private readonly float _003CAspect_003Ek__BackingField;

			private readonly float m_InverseAspect;

			private readonly float m_CenterX;

			public float Aspect
			{
				[CompilerGenerated]
				get
				{
					return _003CAspect_003Ek__BackingField;
				}
			}

			public AspectStretcher(float aspect, float centerX)
			{
				_003CAspect_003Ek__BackingField = 0f;
				m_InverseAspect = 0f;
				m_CenterX = 0f;
			}

			public Vector2 Stretch(Vector2 p)
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector2);
			}

			public Vector2 Unstretch(Vector2 p)
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector2);
			}
		}

		private struct PolygonSolution
		{
			public List<List<ClipperLib.IntPoint>> polygons;

			public float frustumHeight;

			public bool IsNull
			{
				get
				{
					return false;
				}
			}

			public bool StateChanged([In][IsReadOnly] ref List<List<ClipperLib.IntPoint>> paths)
			{
				return false;
			}
		}

		public enum BakingState
		{
			BAKING = 0,
			BAKED = 1,
			TIMEOUT = 2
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

		public ConfinerOven([In][IsReadOnly] ref List<List<Vector2>> inputPath, [In][IsReadOnly] ref float aspectRatio, float maxFrustumHeight, float skeletonPadding)
		{
		}

		public BakedSolution GetBakedSolution(float frustumHeight)
		{
			return null;
		}

		private void Initialize([In][IsReadOnly] ref List<List<Vector2>> inputPath, [In][IsReadOnly] ref float aspectRatio, float maxFrustumHeight, float skeletonPadding)
		{
		}

		public void BakeConfiner(float maxComputationTimePerFrameInSeconds)
		{
		}
	}
}
