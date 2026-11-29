using System;
using Framework.Replication.EnumItem;
using References.Attributes;

namespace Models.References.WeightItems;

[BinarySerializable]
public class WeightItem<T> where T : class, IEnumItem
{
	public int Weight { get; }

	public Func<T> ItemFunc { get; }

	public T Item => null;

	public WeightItem(int weight, Func<T> itemFunc)
	{
	}

	public static WeightItem<T> New(int weight, T item)
	{
		return null;
	}
}
