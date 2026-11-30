using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using Unity.Mathematics;

namespace UnityEngine.Splines
{
	[AddComponentMenu("Splines/Spline Container")]
	[HelpURL("https://docs.unity3d.com/Packages/com.unity.splines@latest/index.html?subfolder=/manual/spline-component.html")]
	[ExecuteAlways]
	public sealed class SplineContainer : MonoBehaviour, ISplineContainer, ISerializationCallbackReceiver
	{
		private struct SplineToNative
		{
			public ISpline spline;

			public NativeSpline nativeSpline;
		}

		private const string k_IconPath = "Packages/com.unity.splines/Editor/Editor Resources/Icons/SplineComponent.png";

		private const string k_HelpUrl = "https://docs.unity3d.com/Packages/com.unity.splines@latest/index.html?subfolder=/manual/spline-component.html";

		[SerializeField]
		[Obsolete]
		[HideInInspector]
		private Spline m_Spline;

		[SerializeField]
		private Spline[] m_Splines;

		[SerializeField]
		private KnotLinkCollection m_Knots;

		[TupleElementNames(new string[] { "previousIndex", "newIndex" })]
		private List<ValueTuple<int, int>> m_ReorderedSplinesIndices;

		private List<int> m_RemovedSplinesIndices;

		private List<int> m_AddedSplinesIndices;

		private ReadOnlyCollection<Spline> m_ReadOnlySplines;

		private Dictionary<ISpline, NativeSpline> m_NativeSplinesCache;

		private float4x4 m_NativeSplinesCacheTransform;

		private static List<SplineToNative> s_AllocPreventionHelperBuffer;

		public IReadOnlyList<Spline> Splines
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public KnotLinkCollection KnotLinkCollection
		{
			get
			{
				return null;
			}
		}

		public Spline this[int index]
		{
			get
			{
				return null;
			}
		}

		private bool IsNonUniformlyScaled
		{
			get
			{
				return false;
			}
		}

		public Spline Spline
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static event Action<SplineContainer, int> SplineAdded
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public static event Action<SplineContainer, int> SplineRemoved
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public static event Action<SplineContainer, int, int> SplineReordered
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		private static int IndexOf(IReadOnlyList<Spline> self, Spline elementToFind)
		{
			return 0;
		}

		~SplineContainer()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnDestroy()
		{
		}

		public void Warmup()
		{
		}

		internal void ClearCaches()
		{
		}

		private void DisposeNativeSplinesCache()
		{
		}

		private void OnSplineChanged(Spline spline, int index, SplineModification modificationType)
		{
		}

		private void OnKnotModified(Spline spline, int index)
		{
		}

		public bool Evaluate(float t, out float3 position, out float3 tangent, out float3 upVector)
		{
			position = default(float3);
			tangent = default(float3);
			upVector = default(float3);
			return false;
		}

		public bool Evaluate(int splineIndex, float t, out float3 position, out float3 tangent, out float3 upVector)
		{
			position = default(float3);
			tangent = default(float3);
			upVector = default(float3);
			return false;
		}

		public bool Evaluate<T>(T spline, float t, out float3 position, out float3 tangent, out float3 upVector) where T : ISpline
		{
			position = default(float3);
			tangent = default(float3);
			upVector = default(float3);
			return false;
		}

		public float3 EvaluatePosition(float t)
		{
			return default(float3);
		}

		public float3 EvaluatePosition(int splineIndex, float t)
		{
			return default(float3);
		}

		public float3 EvaluatePosition<T>(T spline, float t) where T : ISpline
		{
			return default(float3);
		}

		public float3 EvaluateTangent(float t)
		{
			return default(float3);
		}

		public float3 EvaluateTangent(int splineIndex, float t)
		{
			return default(float3);
		}

		public float3 EvaluateTangent<T>(T spline, float t) where T : ISpline
		{
			return default(float3);
		}

		public float3 EvaluateUpVector(float t)
		{
			return default(float3);
		}

		public float3 EvaluateUpVector(int splineIndex, float t)
		{
			return default(float3);
		}

		public float3 EvaluateUpVector<T>(T spline, float t) where T : ISpline
		{
			return default(float3);
		}

		public float3 EvaluateAcceleration(float t)
		{
			return default(float3);
		}

		public float3 EvaluateAcceleration(int splineIndex, float t)
		{
			return default(float3);
		}

		public float3 EvaluateAcceleration<T>(T spline, float t) where T : ISpline
		{
			return default(float3);
		}

		public float CalculateLength()
		{
			return 0f;
		}

		public float CalculateLength(int splineIndex)
		{
			return 0f;
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}

		private NativeSpline GetOrBakeNativeSpline<T>(T spline) where T : ISpline
		{
			return default(NativeSpline);
		}
	}
}
