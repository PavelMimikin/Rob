using Game.Battle.Entities.Player.Models;
using Game.Battle.Inventory;
using Models.Models.VehicleTrunk;
using Models.Models.VehicleTrunkInventories;

namespace Game.Battle.EntityModel.CarTrunk.Models;

public class VehicleTrunkEntityModel : EntityModel
{
	public VehicleTrunkModel ServerModel { get; }

	public BusySlotsModel BusySlotsModel { get; }

	public ChangedSlotsInventoryModel ChangedSlotsInventoryModel { get; }

	public InventoryShadowAreaModel ShadowAreaModel { get; }

	public VehicleTrunkInventoriesModel InventoriesModel { get; }

	public VehicleTrunkEntityModel(int id, VehicleTrunkModel model)
		: base(0)
	{
	}
}
