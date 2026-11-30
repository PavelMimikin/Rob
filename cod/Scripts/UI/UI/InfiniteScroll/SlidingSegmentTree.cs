using System;

namespace UI.InfiniteScroll
{
	public class SlidingSegmentTree
	{
		private class SegmentTree
		{
			private readonly float[] _tree;

			private readonly int _capacity;

			private readonly Func<int, float> _getValue;

			public SegmentTree(int capacity, Func<int, float> getValue)
			{
			}

			public float Query(int from, int to)
			{
				return 0f;
			}

			public void Build()
			{
			}

			public void UpdateValue(int index)
			{
			}

			private void UpdateValue(int node, int start, int end, int index, float newValue)
			{
			}

			private void Build(int node, int start, int end, int depth)
			{
			}

			private float Query(int node, int start, int end, int from, int to)
			{
				return 0f;
			}

			public int FindMinIndexForSum(float x)
			{
				return 0;
			}

			private int FindMinIndexForSum(int node, int start, int end, float x)
			{
				return 0;
			}
		}

		private readonly int _capacity;

		private readonly SegmentTree _tree;

		private int _slidingPivot;

		public SlidingSegmentTree(int capacity, Func<int, float> getValue)
		{
		}

		public void SlideForward()
		{
		}

		public float GetTotalValue()
		{
			return 0f;
		}

		public float QuerySum(int from, int to)
		{
			return 0f;
		}

		public int QueryIndex(float sum)
		{
			return 0;
		}

		public void Build()
		{
		}

		public void UpdateValueAtIndex(int index)
		{
		}

		private int InnerIndex(int index)
		{
			return 0;
		}

		private int Index(int innerIndex)
		{
			return 0;
		}
	}
}
