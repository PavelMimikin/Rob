using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Mathematics;

namespace UnityEngine.Splines
{
	public struct NativeSpline : ISpline, IReadOnlyList<BezierKnot>, IEnumerable<BezierKnot>, IEnumerable, IReadOnlyCollection<BezierKnot>, IDisposable
	{
		private struct Slice<T> : IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T> where T : struct
		{
			private NativeSlice<T> m_Slice;

			public int Count
			{
				get
				{
					return 0;
				}
			}

			public T this[int index]
			{
				get
				{
					return default(T);
				}
			}

			public Slice(NativeArray<T> array, int start, int count)
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				//IL_0009: Unknown result type (might be due to invalid IL or missing references)
				//IL_000a: Unknown result type (might be due to invalid IL or missing references)
				m_Slice = default(NativeSlice<T>);
			}

			public IEnumerator<T> GetEnumerator()
			{
				return null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		[ReadOnly]
		private NativeArray<BezierKnot> m_Knots;

		[ReadOnly]
		private NativeArray<BezierCurve> m_Curves;

		[ReadOnly]
		private NativeArray<DistanceToInterpolation> m_SegmentLengthsLookupTable;

		[ReadOnly]
		private NativeArray<float3> m_UpVectorsLookupTable;

		private bool m_Closed;

		private float m_Length;

		private const int k_SegmentResolution = 30;

		public NativeArray<BezierKnot> Knots
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(NativeArray<BezierKnot>);
			}
		}

		public NativeArray<BezierCurve> Curves
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(NativeArray<BezierCurve>);
			}
		}

		public bool Closed
		{
			get
			{
				return false;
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

		public float GetLength()
		{
			return 0f;
		}

		public IEnumerator<BezierKnot> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		public NativeSpline(ISpline spline, Allocator allocator = (Allocator)2)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			m_Knots = default(NativeArray<BezierKnot>);
			m_Curves = default(NativeArray<BezierCurve>);
			m_SegmentLengthsLookupTable = default(NativeArray<DistanceToInterpolation>);
			m_UpVectorsLookupTable = default(NativeArray<float3>);
			m_Closed = false;
			m_Length = 0f;
		}

		public NativeSpline(ISpline spline, bool cacheUpVectors, Allocator allocator = (Allocator)2)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			m_Knots = default(NativeArray<BezierKnot>);
			m_Curves = default(NativeArray<BezierCurve>);
			m_SegmentLengthsLookupTable = default(NativeArray<DistanceToInterpolation>);
			m_UpVectorsLookupTable = default(NativeArray<float3>);
			m_Closed = false;
			m_Length = 0f;
		}

		public NativeSpline(ISpline spline, float4x4 transform, Allocator allocator = (Allocator)2)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			m_Knots = default(NativeArray<BezierKnot>);
			m_Curves = default(NativeArray<BezierCurve>);
			m_SegmentLengthsLookupTable = default(NativeArray<DistanceToInterpolation>);
			m_UpVectorsLookupTable = default(NativeArray<float3>);
			m_Closed = false;
			m_Length = 0f;
		}

		public NativeSpline(ISpline spline, float4x4 transform, bool cacheUpVectors, Allocator allocator = (Allocator)2)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			m_Knots = default(NativeArray<BezierKnot>);
			m_Curves = default(NativeArray<BezierCurve>);
			m_SegmentLengthsLookupTable = default(NativeArray<DistanceToInterpolation>);
			m_UpVectorsLookupTable = default(NativeArray<float3>);
			m_Closed = false;
			m_Length = 0f;
		}

		public NativeSpline(IReadOnlyList<BezierKnot> knots, bool closed, float4x4 transform, Allocator allocator = (Allocator)2)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			m_Knots = default(NativeArray<BezierKnot>);
			m_Curves = default(NativeArray<BezierCurve>);
			m_SegmentLengthsLookupTable = default(NativeArray<DistanceToInterpolation>);
			m_UpVectorsLookupTable = default(NativeArray<float3>);
			m_Closed = false;
			m_Length = 0f;
		}

		public NativeSpline(IReadOnlyList<BezierKnot> knots, bool closed, float4x4 transform, bool cacheUpVectors, Allocator allocator = (Allocator)2)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			m_Knots = default(NativeArray<BezierKnot>);
			m_Curves = default(NativeArray<BezierCurve>);
			m_SegmentLengthsLookupTable = default(NativeArray<DistanceToInterpolation>);
			m_UpVectorsLookupTable = default(NativeArray<float3>);
			m_Closed = false;
			m_Length = 0f;
		}

		public NativeSpline(IReadOnlyList<BezierKnot> knots, IReadOnlyList<int> splits, bool closed, float4x4 transform, Allocator allocator = (Allocator)2)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			m_Knots = default(NativeArray<BezierKnot>);
			m_Curves = default(NativeArray<BezierCurve>);
			m_SegmentLengthsLookupTable = default(NativeArray<DistanceToInterpolation>);
			m_UpVectorsLookupTable = default(NativeArray<float3>);
			m_Closed = false;
			m_Length = 0f;
		}

		public NativeSpline(IReadOnlyList<BezierKnot> knots, IReadOnlyList<int> splits, bool closed, float4x4 transform, bool cacheUpVectors, Allocator allocator = (Allocator)2)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			m_Knots = default(NativeArray<BezierKnot>);
			m_Curves = default(NativeArray<BezierCurve>);
			m_SegmentLengthsLookupTable = default(NativeArray<DistanceToInterpolation>);
			m_UpVectorsLookupTable = default(NativeArray<float3>);
			m_Closed = false;
			m_Length = 0f;
		}

		public BezierCurve GetCurve(int index)
		{
			return default(BezierCurve);
		}

		public float GetCurveLength(int curveIndex)
		{
			return 0f;
		}

		public float3 GetCurveUpVector(int index, float t)
		{
			return default(float3);
		}

		public void Dispose()
		{
		}

		public float GetCurveInterpolation(int curveIndex, float curveDistance)
		{
			return 0f;
		}
	}
}
