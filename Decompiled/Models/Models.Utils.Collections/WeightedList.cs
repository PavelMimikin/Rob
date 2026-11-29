using System;
using System.Collections.Generic;

namespace Models.Utils.Collections;

public class WeightedList<T>
{
	private readonly List<(T Item, int Weight)> _list;

	private int _weightTotal;

	public int Count => 0;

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
		item = default;
		index = default;
		return false;
	}
}
