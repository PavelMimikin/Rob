using Framework.Replication.Enum;
using Models.References.CargoInventory;
using References.Attributes;

namespace Models.References.Cargo;

[BinarySerializable]
public class CargoInventoryConfig
{
	public ReadOnlyEnum<CargoInventorySlotDescription> LargestCargoInventorySlots { get; }

	public CargoInventoryDescription ShelvingMaxSlots { get; }

	public CargoInventoryDescription VehicleLoot { get; }

	public CargoInventoryDescription VehicleTrunk { get; }

	public CargoInventoryDescription BuilderLootPage { get; }

	public CargoInventoryDescription ChargeWorkbench { get; }

	public CargoInventoryConfig(ReadOnlyEnum<CargoInventorySlotDescription> largestCargoInventorySlots, CargoInventoryDescription shelvingMaxSlots, CargoInventoryDescription vehicleLoot, CargoInventoryDescription vehicleTrunk, CargoInventoryDescription builderLootPage, CargoInventoryDescription chargeWorkbench)
	{
	}
}
