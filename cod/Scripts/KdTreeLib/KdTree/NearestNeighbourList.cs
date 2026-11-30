namespace KdTree
{
	public class NearestNeighbourList<TItem, TDistance> : INearestNeighbourList<TItem, TDistance>
	{
		private PriorityQueue<TItem, TDistance> queue;

		private ITypeMath<TDistance> distanceMath;

		private int maxCapacity;

		public int MaxCapacity
		{
			get
			{
				return 0;
			}
		}

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public bool IsCapacityReached
		{
			get
			{
				return false;
			}
		}

		public NearestNeighbourList(int maxCapacity, ITypeMath<TDistance> distanceMath)
		{
		}

		public NearestNeighbourList(ITypeMath<TDistance> distanceMath)
		{
		}

		public bool Add(TItem item, TDistance distance)
		{
			return false;
		}

		public TItem GetFurtherest()
		{
			return default(TItem);
		}

		public TDistance GetFurtherestDistance()
		{
			return default(TDistance);
		}

		public TItem RemoveFurtherest()
		{
			return default(TItem);
		}
	}
}
