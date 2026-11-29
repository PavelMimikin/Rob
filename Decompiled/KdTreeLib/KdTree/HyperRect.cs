namespace KdTree;

public struct HyperRect<T>
{
	private T[] minPoint;

	private T[] maxPoint;

	public T[] MinPoint
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public T[] MaxPoint
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public static HyperRect<T> Infinite(int dimensions, ITypeMath<T> math)
	{
		return default;
	}

	public T[] GetClosestPoint(T[] toPoint, ITypeMath<T> math)
	{
		return null;
	}

	public HyperRect<T> Clone()
	{
		return default;
	}
}
