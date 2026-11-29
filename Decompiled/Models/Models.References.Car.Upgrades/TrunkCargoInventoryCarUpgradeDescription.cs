using System;
using Models.References.Inventory;
using References.Attributes;

namespace Models.References.Car.Upgrades;

[BinarySerializable]
public class TrunkCargoInventoryCarUpgradeDescription : CarUpgradeDescription
{
	public int AdditionalSlots { get; }

	public TrunkCargoInventoryCarUpgradeDescription(string id, int index, Func<InventoryItemDescription> itemFunc, int additionalSlots)
		: base(null, 0, null, null)
	{
	}
}
