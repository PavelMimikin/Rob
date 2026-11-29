using System;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CargoExchangeWorkbench;

[BinarySerializable]
public class CargoExchangeWorkbenchSpeedupUpgradeDescription : MyEnumItem
{
	public Func<InventoryItemDescription> InventoryItemFunc { get; }

	public InventoryItemDescription InventoryItem => null;

	public float SpeedupPercent { get; }

	public CargoExchangeWorkbenchSpeedupUpgradeDescription(string id, int index, Func<InventoryItemDescription> inventoryItemFunc, float speedupPercent)
		: base(null, 0)
	{
	}
}
