using System;
using System.Collections;
using System.Collections.Generic;

namespace UnityEngine.Splines
{
	[Serializable]
	public sealed class KnotLinkCollection
	{
		[Serializable]
		private sealed class KnotLink : IReadOnlyList<SplineKnotIndex>, IEnumerable<SplineKnotIndex>, IEnumerable, IReadOnlyCollection<SplineKnotIndex>
		{
			public SplineKnotIndex[] Knots;

			public int Count
			{
				get
				{
					return 0;
				}
			}

			public SplineKnotIndex this[int index]
			{
				get
				{
					return default(SplineKnotIndex);
				}
			}

			public IEnumerator<SplineKnotIndex> GetEnumerator()
			{
				return null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		[SerializeField]
		private KnotLink[] m_KnotsLink;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		private KnotLink GetKnotLinksInternal(SplineKnotIndex index)
		{
			return null;
		}

		public bool TryGetKnotLinks(SplineKnotIndex knotIndex, out IReadOnlyList<SplineKnotIndex> linkedKnots)
		{
			linkedKnots = null;
			return false;
		}

		public IReadOnlyList<SplineKnotIndex> GetKnotLinks(SplineKnotIndex knotIndex)
		{
			return null;
		}

		public void Clear()
		{
		}

		public void Link(SplineKnotIndex knotA, SplineKnotIndex knotB)
		{
		}

		public void Unlink(SplineKnotIndex knot)
		{
		}

		public void SplineRemoved(int splineIndex)
		{
		}

		public void SplineIndexChanged(int previousIndex, int newIndex)
		{
		}

		public void KnotIndexChanged(int splineIndex, int previousKnotIndex, int newKnotIndex)
		{
		}

		public void KnotIndexChanged(SplineKnotIndex previousIndex, SplineKnotIndex newIndex)
		{
		}

		public void KnotRemoved(int splineIndex, int knotIndex)
		{
		}

		public void KnotRemoved(SplineKnotIndex index)
		{
		}

		public void KnotInserted(int splineIndex, int knotIndex)
		{
		}

		public void KnotInserted(SplineKnotIndex index)
		{
		}

		public void ShiftKnotIndices(SplineKnotIndex index, int offset)
		{
		}
	}
}
