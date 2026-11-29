using System.Collections.Generic;
using Models.References.Inventory;
using References.Attributes;

namespace Models.References;

[BinarySerializable]
public class InventoryItemsPrice
{
	public IReadOnlyList<InventoryItemWithAmount> Items { get; }

	public InventoryItemsPrice(IReadOnlyList<InventoryItemWithAmount> items)
	{
	}
}
