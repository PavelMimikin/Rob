using System;
using System.Collections.Generic;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Barter;

[BinarySerializable]
public class BarterRecipeDescription : MyEnumItem
{
	public Lazy<IReadOnlyDictionary<InventoryItemDescription, int>> LazyItems { get; }

	public IReadOnlyDictionary<InventoryItemDescription, int> Items => null;

	public Func<InventoryItemDescription> ResultItemFunc { get; }

	public InventoryItemDescription ResultItem => null;

	public BarterRecipeDescription(string id, int index, Lazy<IReadOnlyDictionary<InventoryItemDescription, int>> lazyItems, Func<InventoryItemDescription> resultItemFunc)
		: base(null, 0)
	{
	}
}
