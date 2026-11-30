using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Unity.Mathematics;

namespace UnityEngine.Splines
{
	public struct SplineSlice<T> : ISpline, IReadOnlyList<BezierKnot>, IEnumerable<BezierKnot>, IEnumerable, IReadOnlyCollection<BezierKnot> where T : ISpline
	{
		[CompilerGenerated]
		private sealed class _003CGetEnumerator_003Ed__10 : IEnumerator<BezierKnot>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private BezierKnot _003C_003E2__current;

			public SplineSlice<T> _003C_003E4__this;

			private int _003Ci_003E5__2;

			private int _003Cc_003E5__3;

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
			public _003CGetEnumerator_003Ed__10(int _003C_003E1__state)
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

		public T Spline;

		public SplineRange Range;

		public float4x4 Transform;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public bool Closed
		{
			get
			{
				return false;
			}
		}

		public BezierKnot this[int index]
		{
			get
			{
				return default(BezierKnot);
			}
		}

		private static BezierKnot FlipTangents(BezierKnot knot)
		{
			return default(BezierKnot);
		}

		[IteratorStateMachine(typeof(SplineSlice<>._003CGetEnumerator_003Ed__10))]
		public IEnumerator<BezierKnot> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		public SplineSlice(T spline, SplineRange range)
		{
			Spline = default(T);
			Range = default(SplineRange);
			Transform = default(float4x4);
		}

		public SplineSlice(T spline, SplineRange range, float4x4 transform)
		{
			Spline = default(T);
			Range = default(SplineRange);
			Transform = default(float4x4);
		}

		public float GetLength()
		{
			return 0f;
		}

		public BezierCurve GetCurve(int index)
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
