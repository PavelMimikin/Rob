using System;
using System.Collections.Generic;

namespace Models.Utils.Collections.RandomSet
{
	public class RandomSetCollection<T> : IRandomSetCollection<T>
	{
		private readonly Dictionary<T, int> _indexes;

		private T[] _items;

		private readonly Random _random;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public RandomSetCollection(int startCapacity)
		{
		}

		public void Add(T item)
		{
		}

		public void Remove(T item)
		{
		}

		public T GetRandom()
		{
			return default(T);
		}

		private void IncreaseCapacity()
		{
		}
	}
}
