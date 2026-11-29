namespace Core.Collections;

public class CircularBuffer<T>
{
	private readonly T[] _items;

	private int _head;

	private int _count;

	public T this[int index] => default;

	public int Count => 0;

	public int Capacity => 0;

	public CircularBuffer(int capacity)
	{
	}

	public void Add(T item)
	{
	}

	public bool TryGet(out T item)
	{
		item = default;
		return false;
	}

	public void Clear()
	{
	}
}
