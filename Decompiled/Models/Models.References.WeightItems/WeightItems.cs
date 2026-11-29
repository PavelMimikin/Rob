using System;
using System.Collections.Generic;
using Framework.Replication.EnumItem;
using References.Attributes;

namespace Models.References.WeightItems;

[BinarySerializable]
public class WeightItems<T> where T : class, IEnumItem
{
	private readonly float _emptyProbability;

	public int EmptyWeight { get; }

	public int WeightTotal { get; }

	public IReadOnlyList<WeightItem<T>> Items { get; }

	public WeightItems(int emptyWeight, IReadOnlyList<WeightItem<T>> items)
	{
	}

	public bool TryGetItem(Random random, out T item)
	{
		item = null;
		return false;
	}
}
