using System.Collections;
using System.Collections.Generic;

namespace Sentry.Internal;

internal class ConcurrentBagLite<T> : IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable where T : notnull
{
	private readonly List<T> _items;

	public int Count => 0;

	public bool IsEmpty => false;

	public ConcurrentBagLite()
	{
	}

	public ConcurrentBagLite(IEnumerable<T> collection)
	{
	}

	public void Add(T item)
	{
	}

	public void Clear()
	{
	}

	public T[] ToArray()
	{
		return null;
	}

	public IEnumerator<T> GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
