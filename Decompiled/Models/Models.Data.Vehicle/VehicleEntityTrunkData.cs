using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Vehicle.Trunk;

namespace Models.Data.Vehicle;

public abstract class VehicleEntityTrunkData : CompositeData
{
	public VehicleTrunkDescription Description { get; }

	public InventoryData Inventory { get; }

	public InventoryRevealIdData InventoryRevealId { get; }

	public CargoInventoryData CargoInventory { get; }

	public IPrimitiveData<int> InventoryAdditionalLines { get; }

	public IPrimitiveData<int> CargoInventoryAdditionalSlots { get; }

	public IPrimitiveData<string> OwnerNickname { get; }

	public IPrimitiveData<string> OwnerClanTag { get; }

	protected VehicleEntityTrunkData(VehicleTrunkDescription description)
	{
	}
}
