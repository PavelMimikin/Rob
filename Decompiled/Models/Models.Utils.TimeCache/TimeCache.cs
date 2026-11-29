using System.Collections.Generic;

namespace Models.Utils.TimeCache;

public class TimeCache<T> : ITimeCache<T>
{
	private class CacheItem<TItem>
	{
		public long Ts { get; }

		public TItem Item { get; }

		public CacheItem(long ts, TItem item)
		{
		}
	}

	private readonly long _time;

	private readonly LinkedList<CacheItem<T>> _cache;

	private readonly Dictionary<T, LinkedListNode<CacheItem<T>>> _nodes;

	public TimeCache(long time)
	{
	}

	public bool TryGetItemToRemove(long now, out T item)
	{
		item = default;
		return false;
	}

	public void Add(long now, T item)
	{
	}

	public void Remove(T item)
	{
	}
}
