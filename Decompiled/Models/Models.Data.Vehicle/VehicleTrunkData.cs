using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Vehicle;

public class VehicleTrunkData : CompositeData
{
	public InventoryData Inventory { get; }

	public InventoryRevealIdData InventoryRevealId { get; }

	public CargoInventoryData CargoInventory { get; }

	public IPrimitiveData<int> InventoryAdditionalLines { get; }

	public IPrimitiveData<int> CargoInventoryAdditionalSlots { get; }
}
