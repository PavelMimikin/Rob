using System;
using System.Collections;
using System.Collections.Generic;
using Framework.Replication.Enum;

namespace Framework.Replication.Data.ReferenceMap;

public struct ReferenceMapDataEnumerator<TKey, TValue>(IEnum<TKey> @enum, List<TValue> items) : IEnumerator<KeyValuePair<TKey, TValue>>, IEnumerator, IDisposable where TKey : notnull where TValue : notnull
{
	private readonly IEnum<TKey> _enum = null;

	private readonly List<TValue> _items = null;

	private readonly int _count = 0;

	private int _index = 0;

	public KeyValuePair<TKey, TValue> Current { get; private set; } = default;

	object IEnumerator.Current => null;

	public bool MoveNext()
	{
		return false;
	}

	public void Reset()
	{
	}

	public void Dispose()
	{
	}
}
