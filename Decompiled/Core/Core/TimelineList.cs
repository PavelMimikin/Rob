namespace Core;

public class TimelineList<T>
{
	private readonly T[] _array;

	private int _firstIndex;

	private int _lastIndex;

	public T this[int index]
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public T Last => default;

	public int Count => 0;

	private int FirstIndex
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private int LastIndex
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public TimelineList(int capacity)
	{
	}

	public void ReplaceFirst(T item)
	{
	}

	public void AddLast(T item)
	{
	}

	public void RemoveFirst()
	{
	}
}
