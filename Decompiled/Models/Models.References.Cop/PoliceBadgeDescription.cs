using System;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Cop;

[BinarySerializable]
public class PoliceBadgeDescription : MyEnumItem
{
	public Func<InventoryItemDescription> InventoryItemFunc { get; }

	public InventoryItemDescription InventoryItem => null;

	public PoliceBadgeDescription(string id, int index, Func<InventoryItemDescription> inventoryItemFunc)
		: base(null, 0)
	{
	}
}
