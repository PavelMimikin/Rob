using System;
using Models.References.Inventory;
using References.Attributes;

namespace Models.References.Car.Upgrades;

[BinarySerializable]
public class TrunkInventoryCarUpgradeDescription : CarUpgradeDescription
{
	public int AdditionalLines { get; }

	public TrunkInventoryCarUpgradeDescription(string id, int index, Func<InventoryItemDescription> itemFunc, int additionalLines)
		: base(null, 0, null, null)
	{
	}
}
