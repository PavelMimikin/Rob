using Models.Data.VehicleLoot;
using Models.Models.CargoInventory;
using Models.Models.InventoryModel;
using Models.Models.InventoryRevealId;
using Models.Models.PrimitiveModel;

namespace Models.Models.VehicleLootEntityInventory;

public class VehicleLootEntityInventoryModel
{
	public int Id { get; }

	public IInventoryModel Inventory { get; }

	public InventoryRevealIdModel InventoryRevealIdModel { get; }

	public CargoInventoryModel CargoInventoryModel { get; }

	public IPrimitiveModel<string> OwnerNickname { get; }

	public IPrimitiveModel<string> OwnerClanTag { get; }

	public IPrimitiveModel<long> PublicId { get; }

	public VehicleLootEntityInventoryModel(int id, VehicleLootEntityInventoryData data)
	{
	}

	public bool IsEmpty()
	{
		return false;
	}
}
