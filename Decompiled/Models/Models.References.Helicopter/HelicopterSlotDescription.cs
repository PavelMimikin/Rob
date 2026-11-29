using System;
using Models.References.Inventory;
using Models.References.Vehicle.Trunk;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Helicopter;

[BinarySerializable]
public class HelicopterSlotDescription : MyEnumItem
{
	public Func<HelicopterDescription> DefaultHelicopterFunc { get; }

	public HelicopterDescription DefaultHelicopter => null;

	public Func<InventoryItemDescription> InventoryItemFunc { get; }

	public InventoryItemDescription InventoryItem => null;

	public Func<HelicopterTrunkDescription> TrunkFunc { get; }

	public HelicopterTrunkDescription Trunk => null;

	public bool HasTrunk => false;

	public HelicopterSlotDescription(string id, int index, Func<HelicopterDescription> defaultHelicopterFunc, Func<InventoryItemDescription> inventoryItemFunc, Func<HelicopterTrunkDescription> trunkFunc)
		: base(null, 0)
	{
	}
}
