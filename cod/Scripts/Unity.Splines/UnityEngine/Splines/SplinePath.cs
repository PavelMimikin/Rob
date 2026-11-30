using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Unity.Mathematics;

namespace UnityEngine.Splines
{
	public class SplinePath : SplinePath<SplineSlice<Spline>>
	{
		public SplinePath(IEnumerable<SplineSlice<Spline>> slices)
			: base((IEnumerable<SplineSlice<Spline>>)null)
		{
		}
	}
	public class SplinePath<T> : ISpline, IReadOnlyList<BezierKnot>, IEnumerable<BezierKnot>, IEnumerable, IReadOnlyCollection<BezierKnot>, IHasEmptyCurves where T : ISpline
	{
		[CompilerGenerated]
		private sealed class _003CGetEnumerator_003Ed__7 : IEnumerator<BezierKnot>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private BezierKnot _003C_003E2__current;

			public SplinePath<T> _003C_003E4__this;

			private T[] _003C_003E7__wrap1;

			private int _003C_003E7__wrap2;

			private IEnumerator<BezierKnot> _003C_003E7__wrap3;

			BezierKnot IEnumerator<BezierKnot>.Current
			{
				[DebuggerHidden]
				get
				{
					return default(BezierKnot);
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
			public _003CGetEnumerator_003Ed__7(int _003C_003E1__state)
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

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		private T[] m_Splines;

		private int[] m_Splits;

		public IReadOnlyList<T> Slices
		{
			get
			{
				return null;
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

		public BezierKnot this[int index]
		{
			get
			{
				return default(BezierKnot);
			}
		}

		public BezierKnot this[SplineKnotIndex index]
		{
			get
			{
				return default(BezierKnot);
			}
		}

		public bool Closed
		{
			get
			{
				return false;
			}
		}

		public IReadOnlyList<int> EmptyCurves
		{
			get
			{
				return null;
			}
		}

		public SplinePath(IEnumerable<T> slices)
		{
		}

		private void BuildSplitData()
		{
		}

		[IteratorStateMachine(typeof(SplinePath<>._003CGetEnumerator_003Ed__7))]
		public IEnumerator<BezierKnot> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		internal SplineKnotIndex GetBranchKnotIndex(int knot)
		{
			return default(SplineKnotIndex);
		}

		public float GetLength()
		{
			return 0f;
		}

		private bool IsDegenerate(int index)
		{
			return false;
		}

		public BezierCurve GetCurve(int knot)
		{
			return default(BezierCurve);
		}

		public float GetCurveLength(int index)
		{
			return 0f;
		}

		public float3 GetCurveUpVector(int index, float t)
		{
			return default(float3);
		}

		public float GetCurveInterpolation(int curveIndex, float curveDistance)
		{
			return 0f;
		}
	}
}
