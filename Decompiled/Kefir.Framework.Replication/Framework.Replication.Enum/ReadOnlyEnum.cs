using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Framework.Replication.EnumItem;

namespace Framework.Replication.Enum;

public abstract class ReadOnlyEnum<T> : IEnum<T>, IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable where T : class, IEnumItem
{
	private readonly List<T> _items;

	private readonly Dictionary<string, T> _idsCache;

	public int Count => 0;

	public Dictionary<string, T>.KeyCollection Keys => null;

	IEnumerable<string> IEnum<T>.Keys => null;

	public T this[int index] => null;

	public T this[string key] => null;

	protected void AddItem(T item)
	{
	}

	public bool TryFromIndex(int index, [MaybeNullWhen(false)] out T item)
	{
		item = null;
		return false;
	}

	public bool TryFromId(string id, [MaybeNullWhen(false)] out T item)
	{
		item = null;
		return false;
	}

	public List<T>.Enumerator GetEnumerator()
	{
		return default;
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
