using System.Collections.Generic;

namespace Models.Utils.LinkedQueue;

public class LinkedQueue<T> : ILinkedQueue<T>
{
	private readonly LinkedList<T> _queue;

	private readonly Dictionary<T, LinkedListNode<T>> _nodes;

	public int Count => 0;

	public IEnumerable<T> Models => null;

	public bool Contains(T model)
	{
		return false;
	}

	public void Remove(T model)
	{
	}

	public void Add(T model)
	{
	}

	public T ClosestEnd()
	{
		return default;
	}

	public bool IsEmpty()
	{
		return false;
	}

	public void Clear()
	{
	}
}
