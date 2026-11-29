using System;
using System.Collections.Generic;

namespace UnityEngine.ResourceManagement.Util;

internal struct LRUCache<TKey, TValue>(int limit) where TKey : IEquatable<TKey>
{
	public struct Key(TKey k, Type t) : IEquatable<Key>
	{
		private static Type typeType;

		public TKey key = default;

		public Type type = null;

		bool IEquatable<Key>.Equals(Key other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}
	}

	public struct Entry : IEquatable<Entry>
	{
		public LinkedListNode<Key> lruNode;

		public TValue Value;

		public bool Equals(Entry other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}
	}

	public int requestHits = 0;

	public int requestCount = 0;

	private int entryLimit = 0;

	private Dictionary<Key, Entry> cache = null;

	private LinkedList<Key> lru = null;

	public bool TryAdd(TKey id, TValue obj)
	{
		return false;
	}

	public bool TryGet(Type type, TKey id, out TValue val)
	{
		val = default;
		return false;
	}
}
