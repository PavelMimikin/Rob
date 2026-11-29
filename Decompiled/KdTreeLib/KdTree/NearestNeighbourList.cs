namespace KdTree;

public class NearestNeighbourList<TItem, TDistance> : INearestNeighbourList<TItem, TDistance>
{
	private PriorityQueue<TItem, TDistance> queue;

	private ITypeMath<TDistance> distanceMath;

	private int maxCapacity;

	public int MaxCapacity => 0;

	public int Count => 0;

	public bool IsCapacityReached => false;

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
		return default;
	}

	public TDistance GetFurtherestDistance()
	{
		return default;
	}

	public TItem RemoveFurtherest()
	{
		return default;
	}
}
