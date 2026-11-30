using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	public class CollectionCacheContainer<T, U>
	{
		private List<Dictionary<T, U>> resetDictionaryList;

		private List<Dictionary<T, U>> allocateDictionaryList;

		private object threadLockDictionary;

		public Dictionary<T, U> GetDictionary()
		{
			return null;
		}

		public void Clear()
		{
		}
	}
	public class CollectionCacheContainer<T>
	{
		private List<T[]> resetArrayList;

		private List<T[]> allocateArrayList;

		private object threadLockArray;

		private List<List<T>> resetListList;

		private List<List<T>> allocateListList;

		private object threadLockList;

		private List<HashSet<T>> resetHashSetList;

		private List<HashSet<T>> allocateHashSetList;

		private object threadLockHashSet;

		public T[] GetArray(int capacity)
		{
			return null;
		}

		public List<T> GetList()
		{
			return null;
		}

		public HashSet<T> GetHashSet()
		{
			return null;
		}

		public void Clear()
		{
		}
	}
}
