using System;
using System.Collections;
using System.Collections.Generic;

namespace Sentry.Internal;

internal struct HashableGrowableArray<T>(int capacity) : IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T>, IEquatable<HashableGrowableArray<T>> where T : notnull
{
	private GrowableArray<T> _items = default;

	private int _hashCode = 0;

	private bool _sealed = false;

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

	public void Seal()
	{
	}

	public void Trim(int maxWaste)
	{
	}

	public void Add(T item)
	{
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public bool Equals(HashableGrowableArray<T> other)
	{
		return false;
	}

	public override bool Equals(object? obj)
	{
		return false;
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
