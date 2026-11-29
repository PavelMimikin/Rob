using System;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Collection;

[BinarySerializable]
public class CollectionTableUpgradeSlotDescription : MyEnumItem
{
	public Func<InventoryItemDescription> ItemFunc { get; }

	public CollectionTableUpgradeSlotDescription(string id, int index, Func<InventoryItemDescription> itemFunc)
		: base(null, 0)
	{
	}

	public InventoryItemDescription GetItem()
	{
		return null;
	}
}
