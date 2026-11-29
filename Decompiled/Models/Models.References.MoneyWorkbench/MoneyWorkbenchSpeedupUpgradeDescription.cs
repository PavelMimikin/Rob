using System;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.MoneyWorkbench;

[BinarySerializable]
public class MoneyWorkbenchSpeedupUpgradeDescription : MyEnumItem
{
	public float DirtyCashPerPeriodModifier { get; }

	public Func<InventoryItemDescription> ItemFunc { get; }

	public MoneyWorkbenchSpeedupUpgradeDescription(string id, int index, float dirtyCashPerPeriodModifier, Func<InventoryItemDescription> itemFunc)
		: base(null, 0)
	{
	}

	public InventoryItemDescription GetItem()
	{
		return null;
	}
}
