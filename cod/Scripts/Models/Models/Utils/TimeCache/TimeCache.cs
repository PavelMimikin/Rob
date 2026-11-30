using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Models.Utils.TimeCache
{
	public class TimeCache<T> : ITimeCache<T>
	{
		private class CacheItem<TItem>
		{
			[CompilerGenerated]
			private readonly long _003CTs_003Ek__BackingField;

			[CompilerGenerated]
			private readonly TItem _003CItem_003Ek__BackingField;

			public long Ts
			{
				[CompilerGenerated]
				get
				{
					return _003CTs_003Ek__BackingField;
				}
			}

			public TItem Item
			{
				[CompilerGenerated]
				get
				{
					return _003CItem_003Ek__BackingField;
				}
			}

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
			item = default(T);
			return false;
		}

		public void Add(long now, T item)
		{
		}

		public void Remove(T item)
		{
		}
	}
}
