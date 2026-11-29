using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Vehicle.Trunk;

namespace Models.Data.Vehicle;

public abstract class PlotVehicleTrunkEntityData : CompositeData
{
	public VehicleTrunkDescription Description { get; }

	public InventoryData Inventory { get; }

	public InventoryRevealIdData InventoryRevealId { get; }

	public CargoInventoryData CargoInventory { get; }

	public IPrimitiveData<int> InventoryAdditionalLines { get; }

	public IPrimitiveData<int> CargoInventoryAdditionalSlots { get; }

	protected PlotVehicleTrunkEntityData(VehicleTrunkDescription description)
	{
	}

	protected PlotVehicleTrunkEntityData(VehicleTrunkDescription description, InventoryData inventory, InventoryRevealIdData inventoryRevealId, CargoInventoryData cargoInventory, IPrimitiveData<int> inventoryAdditionalLines, IPrimitiveData<int> cargoInventoryAdditionalSlots)
	{
	}
}
