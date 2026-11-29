namespace Framework.Replication.Collection;

public sealed class IndexedQueue<T> where T : notnull
{
	private const int _minCapacity = 4;

	private T[] _items;

	private int _head;

	private int _count;

	public int Count => 0;

	public ref readonly T this[int index]
	{
		get
		{
			throw null;
		}
	}

	public void Enqueue(T item)
	{
	}

	public void Dequeue()
	{
	}

	public void RemoveLast()
	{
	}

	public void Clear()
	{
	}

	private void Grow()
	{
	}
}
