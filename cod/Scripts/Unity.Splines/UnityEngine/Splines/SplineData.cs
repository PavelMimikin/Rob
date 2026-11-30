using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace UnityEngine.Splines
{
	[Serializable]
	public class SplineData<T> : IEnumerable<DataPoint<T>>, IEnumerable, ISplineModificationHandler
	{
		[CompilerGenerated]
		private sealed class _003CGetEnumerator_003Ed__46 : IEnumerator<DataPoint<T>>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private DataPoint<T> _003C_003E2__current;

			public SplineData<T> _003C_003E4__this;

			private int _003Ci_003E5__2;

			private int _003Cc_003E5__3;

			DataPoint<T> IEnumerator<DataPoint<T>>.Current
			{
				[DebuggerHidden]
				get
				{
					return default(DataPoint<T>);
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
			public _003CGetEnumerator_003Ed__46(int _003C_003E1__state)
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

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		private static readonly DataPointComparer<DataPoint<T>> k_DataPointComparer;

		[SerializeField]
		private PathIndexUnit m_IndexUnit;

		[SerializeField]
		private T m_DefaultValue;

		[SerializeField]
		private List<DataPoint<T>> m_DataPoints;

		[NonSerialized]
		private bool m_NeedsSort;

		public DataPoint<T> this[int index]
		{
			get
			{
				return default(DataPoint<T>);
			}
			set
			{
			}
		}

		public PathIndexUnit PathIndexUnit
		{
			get
			{
				return PathIndexUnit.Distance;
			}
			set
			{
			}
		}

		public T DefaultValue
		{
			get
			{
				return default(T);
			}
			set
			{
			}
		}

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public IEnumerable<float> Indexes
		{
			get
			{
				return null;
			}
		}

		[Obsolete("Use Changed instead.", false)]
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

		public event Action Changed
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

		public SplineData()
		{
		}

		public SplineData(T init)
		{
		}

		public SplineData(IEnumerable<DataPoint<T>> dataPoints)
		{
		}

		private void SetDirty()
		{
		}

		public void Add(float t, T data)
		{
		}

		public int Add(DataPoint<T> dataPoint)
		{
			return 0;
		}

		public int AddDataPointWithDefaultValue(float t, bool useDefaultValue = false)
		{
			return 0;
		}

		public void RemoveAt(int index)
		{
		}

		public bool RemoveDataPoint(float t)
		{
			return false;
		}

		public int MoveDataPoint(int index, float newIndex)
		{
			return 0;
		}

		public void Clear()
		{
		}

		private static int Wrap(int value, int lowerBound, int upperBound)
		{
			return 0;
		}

		private int ResolveBinaryIndex(int index, bool wrap)
		{
			return 0;
		}

		private ValueTuple<int, int, float> GetIndex(float t, float splineLength, int knotCount, bool closed)
		{
			return default(ValueTuple<int, int, float>);
		}

		public T Evaluate<TSpline, TInterpolator>(TSpline spline, float t, PathIndexUnit indexUnit, TInterpolator interpolator) where TSpline : ISpline where TInterpolator : IInterpolator<T>
		{
			return default(T);
		}

		public T Evaluate<TSpline, TInterpolator>(TSpline spline, float t, TInterpolator interpolator) where TSpline : ISpline where TInterpolator : IInterpolator<T>
		{
			return default(T);
		}

		public void SetDataPoint(int index, DataPoint<T> value)
		{
		}

		public void SetDataPointNoSort(int index, DataPoint<T> value)
		{
		}

		public void SortIfNecessary()
		{
		}

		internal void ForceSort()
		{
		}

		public void ConvertPathUnit<TSplineType>(TSplineType spline, PathIndexUnit toUnit) where TSplineType : ISpline
		{
		}

		public float GetNormalizedInterpolation<TSplineType>(TSplineType spline, float t) where TSplineType : ISpline
		{
			return 0f;
		}

		[IteratorStateMachine(typeof(SplineData<>._003CGetEnumerator_003Ed__46))]
		public IEnumerator<DataPoint<T>> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		private static float WrapInt(float index, int lowerBound, int upperBound)
		{
			return 0f;
		}

		private static float ClampInt(float index, int lowerBound, int upperBound)
		{
			return 0f;
		}

		void ISplineModificationHandler.OnSplineModified(SplineModificationData data)
		{
		}
	}
}
