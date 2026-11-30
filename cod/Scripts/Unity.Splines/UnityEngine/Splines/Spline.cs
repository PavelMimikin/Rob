using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Unity.Mathematics;

namespace UnityEngine.Splines
{
	[Serializable]
	public class Spline : ISpline, IReadOnlyList<BezierKnot>, IEnumerable<BezierKnot>, IEnumerable, IReadOnlyCollection<BezierKnot>, IList<BezierKnot>, ICollection<BezierKnot>
	{
		[Serializable]
		private sealed class MetaData
		{
			public TangentMode Mode;

			public float Tension;

			private DistanceToInterpolation[] m_DistanceToInterpolation;

			private float3[] m_UpVectors;

			public DistanceToInterpolation[] DistanceToInterpolation
			{
				get
				{
					return null;
				}
			}

			public float3[] UpVectors
			{
				get
				{
					return null;
				}
			}

			public MetaData()
			{
			}

			public MetaData(MetaData toCopy)
			{
			}

			public void InvalidateCache()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003Cget_embeddedSplineData_003Ed__15 : IEnumerable<ISplineModificationHandler>, IEnumerable, IEnumerator<ISplineModificationHandler>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private ISplineModificationHandler _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			public Spline _003C_003E4__this;

			private IEnumerator<SplineDataKeyValuePair<int>> _003C_003E7__wrap1;

			private IEnumerator<SplineDataKeyValuePair<float>> _003C_003E7__wrap2;

			private IEnumerator<SplineDataKeyValuePair<float4>> _003C_003E7__wrap3;

			private IEnumerator<SplineDataKeyValuePair<Object>> _003C_003E7__wrap4;

			ISplineModificationHandler IEnumerator<ISplineModificationHandler>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003Cget_embeddedSplineData_003Ed__15(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void _003C_003Em__Finally1()
			{
			}

			private void _003C_003Em__Finally2()
			{
			}

			private void _003C_003Em__Finally3()
			{
			}

			private void _003C_003Em__Finally4()
			{
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			[DebuggerHidden]
			IEnumerator<ISplineModificationHandler> IEnumerable<ISplineModificationHandler>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		private const TangentMode k_DefaultTangentMode = TangentMode.Broken;

		private const BezierTangent k_DefaultMainTangent = BezierTangent.Out;

		private const int k_BatchModification = -1;

		private const int k_CurveDistanceLutResolution = 30;

		[SerializeField]
		[Obsolete]
		[HideInInspector]
		private SplineType m_EditModeType;

		[SerializeField]
		private List<BezierKnot> m_Knots;

		private float m_Length;

		[SerializeField]
		[HideInInspector]
		private List<MetaData> m_MetaData;

		[SerializeField]
		private bool m_Closed;

		[SerializeField]
		private SplineDataDictionary<int> m_IntData;

		[SerializeField]
		private SplineDataDictionary<float> m_FloatData;

		[SerializeField]
		private SplineDataDictionary<float4> m_Float4Data;

		[SerializeField]
		private SplineDataDictionary<Object> m_ObjectData;

		[TupleElementNames(new string[] { "curve0", "curve1" })]
		private ValueTuple<float, float> m_LastKnotChangeCurveLengths;

		private IEnumerable<ISplineModificationHandler> embeddedSplineData
		{
			[IteratorStateMachine(typeof(_003Cget_embeddedSplineData_003Ed__15))]
			get
			{
				return null;
			}
		}

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		[Obsolete("Use GetTangentMode and SetTangentMode.")]
		public SplineType EditType
		{
			get
			{
				return SplineType.CatmullRom;
			}
			set
			{
			}
		}

		public IEnumerable<BezierKnot> Knots
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool Closed
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public BezierKnot this[int index]
		{
			get
			{
				return default(BezierKnot);
			}
			set
			{
			}
		}

		[Obsolete("Deprecated, use Changed instead.")]
		public event Action changed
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

		public static event Action<Spline, int, SplineModification> Changed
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

		public bool TryGetFloatData(string key, out SplineData<float> data)
		{
			data = null;
			return false;
		}

		public bool TryGetFloat4Data(string key, out SplineData<float4> data)
		{
			data = null;
			return false;
		}

		public bool TryGetIntData(string key, out SplineData<int> data)
		{
			data = null;
			return false;
		}

		public bool TryGetObjectData(string key, out SplineData<Object> data)
		{
			data = null;
			return false;
		}

		public SplineData<float> GetOrCreateFloatData(string key)
		{
			return null;
		}

		public SplineData<float4> GetOrCreateFloat4Data(string key)
		{
			return null;
		}

		public SplineData<int> GetOrCreateIntData(string key)
		{
			return null;
		}

		public SplineData<Object> GetOrCreateObjectData(string key)
		{
			return null;
		}

		public bool RemoveFloatData(string key)
		{
			return false;
		}

		public bool RemoveFloat4Data(string key)
		{
			return false;
		}

		public bool RemoveIntData(string key)
		{
			return false;
		}

		public bool RemoveObjectData(string key)
		{
			return false;
		}

		public IEnumerable<string> GetFloatDataKeys()
		{
			return null;
		}

		public IEnumerable<string> GetFloat4DataKeys()
		{
			return null;
		}

		public IEnumerable<string> GetIntDataKeys()
		{
			return null;
		}

		public IEnumerable<string> GetObjectDataKeys()
		{
			return null;
		}

		public IEnumerable<string> GetSplineDataKeys(EmbeddedSplineDataType type)
		{
			return null;
		}

		public IEnumerable<SplineData<float>> GetFloatDataValues()
		{
			return null;
		}

		public IEnumerable<SplineData<float4>> GetFloat4DataValues()
		{
			return null;
		}

		public IEnumerable<SplineData<int>> GetIntDataValues()
		{
			return null;
		}

		public IEnumerable<SplineData<Object>> GetObjectDataValues()
		{
			return null;
		}

		public void SetFloatData(string key, SplineData<float> value)
		{
		}

		public void SetFloat4Data(string key, SplineData<float4> value)
		{
		}

		public void SetIntData(string key, SplineData<int> value)
		{
		}

		public void SetObjectData(string key, SplineData<Object> value)
		{
		}

		internal void SetDirtyNoNotify()
		{
		}

		internal void SetDirty(SplineModification modificationEvent, int knotIndex = -1)
		{
		}

		protected virtual void OnSplineChanged()
		{
		}

		private void EnsureMetaDataValid()
		{
		}

		public void EnforceTangentModeNoNotify(int index)
		{
		}

		public void EnforceTangentModeNoNotify(SplineRange range)
		{
		}

		public TangentMode GetTangentMode(int index)
		{
			return TangentMode.AutoSmooth;
		}

		public void SetTangentMode(TangentMode mode)
		{
		}

		public void SetTangentMode(int index, TangentMode mode, BezierTangent main = BezierTangent.Out)
		{
		}

		public void SetTangentMode(SplineRange range, TangentMode mode, BezierTangent main = BezierTangent.Out)
		{
		}

		public void SetTangentModeNoNotify(int index, TangentMode mode, BezierTangent main = BezierTangent.Out)
		{
		}

		private void ApplyTangentModeNoNotify(int index, BezierTangent main = BezierTangent.Out)
		{
		}

		public float GetAutoSmoothTension(int index)
		{
			return 0f;
		}

		public void SetAutoSmoothTension(int index, float tension)
		{
		}

		public void SetAutoSmoothTension(SplineRange range, float tension)
		{
		}

		public void SetAutoSmoothTensionNoNotify(int index, float tension)
		{
		}

		public void SetAutoSmoothTensionNoNotify(SplineRange range, float tension)
		{
		}

		private void SetAutoSmoothTensionInternal(SplineRange range, float tension, bool setDirty)
		{
		}

		internal void CheckAutoSmoothExtremityKnots()
		{
		}

		public int IndexOf(BezierKnot item)
		{
			return 0;
		}

		public void Insert(int index, BezierKnot knot)
		{
		}

		public void Insert(int index, BezierKnot knot, TangentMode mode)
		{
		}

		public void Insert(int index, BezierKnot knot, TangentMode mode, float tension)
		{
		}

		private void InsertNoNotify(int index, BezierKnot knot, TangentMode mode, float tension)
		{
		}

		internal void InsertOnCurve(int index, float curveT)
		{
		}

		public void RemoveAt(int index)
		{
		}

		public void SetKnot(int index, BezierKnot value, BezierTangent main = BezierTangent.Out)
		{
		}

		public void SetKnotNoNotify(int index, BezierKnot value, BezierTangent main = BezierTangent.Out)
		{
		}

		public Spline()
		{
		}

		public Spline(int knotCapacity, bool closed = false)
		{
		}

		public Spline(IEnumerable<BezierKnot> knots, bool closed = false)
		{
		}

		public Spline(IEnumerable<float3> knotPositions, TangentMode tangentMode = TangentMode.AutoSmooth, bool closed = false)
		{
		}

		public Spline(Spline spline)
		{
		}

		public BezierCurve GetCurve(int index)
		{
			return default(BezierCurve);
		}

		public float GetCurveLength(int index)
		{
			return 0f;
		}

		public float GetLength()
		{
			return 0f;
		}

		private DistanceToInterpolation[] GetCurveDistanceLut(int index)
		{
			return null;
		}

		public float GetCurveInterpolation(int curveIndex, float curveDistance)
		{
			return 0f;
		}

		private void WarmUpCurveUps()
		{
		}

		public float3 GetCurveUpVector(int index, float t)
		{
			return default(float3);
		}

		public void Warmup()
		{
		}

		public void Resize(int newSize)
		{
		}

		public BezierKnot[] ToArray()
		{
			return null;
		}

		public void Copy(Spline copyFrom)
		{
		}

		public IEnumerator<BezierKnot> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		public void Add(BezierKnot item)
		{
		}

		public void Add(float3 knotPosition, TangentMode tangentMode = TangentMode.AutoSmooth)
		{
		}

		public void AddRange(IEnumerable<float3> knotPositions, TangentMode tangentMode = TangentMode.AutoSmooth)
		{
		}

		public void Insert(int index, float3 knotPosition, TangentMode tangentMode = TangentMode.AutoSmooth)
		{
		}

		public void InsertRange(int index, IEnumerable<float3> knotPositions, TangentMode tangentMode = TangentMode.AutoSmooth)
		{
		}

		private void InsertRangeNoNotify(int index, IEnumerable<float3> knotPositions, TangentMode tangentMode = TangentMode.AutoSmooth, bool cacheCurves = false)
		{
		}

		public void Add(BezierKnot item, TangentMode mode)
		{
		}

		public void Add(BezierKnot item, TangentMode mode, float tension)
		{
		}

		public void Add(Spline spline)
		{
		}

		public void Clear()
		{
		}

		public bool Contains(BezierKnot item)
		{
			return false;
		}

		public void CopyTo(BezierKnot[] array, int arrayIndex)
		{
		}

		public bool Remove(BezierKnot item)
		{
			return false;
		}

		internal void RemoveUnusedSplineData()
		{
		}

		internal void CacheKnotOperationCurves(int index)
		{
		}
	}
}
