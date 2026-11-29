namespace System.Collections.Generic.Enumerable;

internal static class EnumerableIList
{
	public static EnumerableIList<T> Create<T>(IList<T> list) where T : notnull
	{
		return default;
	}
}
internal struct EnumerableIList<T>(IList<T> list) : IEnumerableIList<T>, IEnumerable<T>, IEnumerable, IList<T>, ICollection<T> where T : notnull
{
	private readonly IList<T> _list = null;

	public static EnumerableIList<T> Empty;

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

	public int Count => 0;

	public bool IsReadOnly => false;

	public EnumeratorIList<T> GetEnumerator()
	{
		return default;
	}

	public static implicit operator EnumerableIList<T>(List<T> list)
	{
		return default;
	}

	public static implicit operator EnumerableIList<T>(T[] array)
	{
		return default;
	}

	public void Add(T item)
	{
	}

	public void Clear()
	{
	}

	public bool Contains(T item)
	{
		return false;
	}

	public void CopyTo(T[] array, int arrayIndex)
	{
	}

	public int IndexOf(T item)
	{
		return 0;
	}

	public void Insert(int index, T item)
	{
	}

	public bool Remove(T item)
	{
		return false;
	}

	public void RemoveAt(int index)
	{
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		return null;
	}
}
