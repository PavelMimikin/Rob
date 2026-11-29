using System;
using Models.References.Inventory;
using References.Attributes;

namespace Models.References;

[BinarySerializable]
public class BreachConfig
{
	public Func<InventoryItemDescription> ShelvingBreachItemFunc { get; }

	public InventoryItemDescription ShelvingBreachItem => null;

	public Func<InventoryItemDescription> StorageBreachItemFunc { get; }

	public InventoryItemDescription StorageBreachItem => null;

	public Func<InventoryItemDescription> VehicleTrunkBreachItemFunc { get; }

	public InventoryItemDescription VehicleTrunkBreachItem => null;

	public long BuilderBreachDuration { get; }

	public long RepairDuration { get; }

	public long VehicleTrunkBreachCastTime { get; }

	public long VehicleTrunkBreachDuration { get; }

	public BreachConfig(Func<InventoryItemDescription> shelvingBreachItemFunc, Func<InventoryItemDescription> storageBreachItemFunc, Func<InventoryItemDescription> vehicleTrunkBreachItemFunc, long builderBreachDuration, long repairDuration, long vehicleTrunkBreachCastTime, long vehicleTrunkBreachDuration)
	{
	}
}
