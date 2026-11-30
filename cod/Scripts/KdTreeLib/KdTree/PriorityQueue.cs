namespace KdTree
{
	public class PriorityQueue<TItem, TPriority> : IPriorityQueue<TItem, TPriority>
	{
		private ITypeMath<TPriority> priorityMath;

		private ItemPriority<TItem, TPriority>[] queue;

		private int capacity;

		private int count;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public PriorityQueue(int capacity, ITypeMath<TPriority> priorityMath)
		{
		}

		public PriorityQueue(ITypeMath<TPriority> priorityMath)
		{
		}

		private void ExpandCapacity()
		{
		}

		public void Enqueue(TItem item, TPriority priority)
		{
		}

		public TItem Dequeue()
		{
			return default(TItem);
		}

		private void ReorderItem(int index, int direction)
		{
		}

		public TItem GetHighest()
		{
			return default(TItem);
		}

		public TPriority GetHighestPriority()
		{
			return default(TPriority);
		}

		public void DeleteItem(TItem item)
		{
		}
	}
}
