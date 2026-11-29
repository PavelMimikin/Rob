using Framework.Replication.Data;
using Models.Data.Vehicle;
using Models.Models.CargoInventory;
using Models.Models.InventoryModel;
using Models.Models.InventoryRevealId;
using Models.Models.PrimitiveModel;

namespace Models.Models.VehicleTrunk;

public class VehicleTrunkModel
{
	public int Id { get; }

	public IPrimitiveModel<int> InventoryAdditionalLines { get; }

	public IInventoryModel Inventory { get; }

	public InventoryRevealIdModel InventoryRevealIdModel { get; }

	public IPrimitiveModel<int> CargoInventoryAdditionalSlots { get; }

	public CargoInventoryModel CargoInventoryModel { get; }

	public IPrimitiveModel<string> OwnerNickname { get; }

	public IPrimitiveModel<string> OwnerClanTag { get; }

	public IData InventoryData { get; }

	public IData CargoInventoryData { get; }

	public VehicleTrunkModel(int id, VehicleEntityTrunkData data)
	{
	}
}
