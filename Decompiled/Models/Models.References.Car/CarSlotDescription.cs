using System;
using Models.References.Inventory;
using Models.References.Vehicle.Trunk;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Car;

[BinarySerializable]
public class CarSlotDescription : MyEnumItem
{
	public Func<CarDescription> DefaultCarFunc { get; }

	public CarDescription DefaultCar => null;

	public Func<InventoryItemDescription> InventoryItemFunc { get; }

	public InventoryItemDescription InventoryItem => null;

	public Func<CarTrunkDescription> TrunkFunc { get; }

	public CarTrunkDescription Trunk => null;

	public bool HasTrunk => false;

	public bool HasUpgradeSlots { get; }

	public CarSlotDescription(string id, int index, Func<CarDescription> defaultCarFunc, Func<InventoryItemDescription> inventoryItemFunc, Func<CarTrunkDescription> trunkFunc, bool hasUpgradeSlots)
		: base(null, 0)
	{
	}
}
