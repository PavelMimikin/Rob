using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Models.Utils.Collections
{
	public class WeightedList<T>
	{
		[TupleElementNames(new string[] { "Item", "Weight" })]
		private readonly List<ValueTuple<T, int>> _list;

		private int _weightTotal;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public WeightedList(int capacity = 30)
		{
		}

		public void Add(T item, int weight)
		{
		}

		public void RemoveAt(int idx)
		{
		}

		public void Clear()
		{
		}

		public bool TryGetRandom(Random random, out T item, out int index)
		{
			item = default(T);
			index = default(int);
			return false;
		}
	}
}
