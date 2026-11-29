using System.Collections;
using System.Collections.Generic;

namespace Framework.Replication.Enumerable;

public readonly struct Enumerable<TItem, TEnumerator>(TEnumerator enumerator) : IEnumerable<TItem>, IEnumerable where TEnumerator : struct, IEnumerator<TItem>
{
	private readonly TEnumerator _enumerator = default;

	public TEnumerator GetEnumerator()
	{
		return default;
	}

	IEnumerator<TItem> IEnumerable<TItem>.GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
