using Models.Models.VehicleLootEntityInventory;

namespace Game.Battle.EntityModel.VehicleLoot;

public class VehicleLootInventoryEntityModel : EntityModel
{
	public VehicleLootEntityInventoryModel ServerModel { get; }

	public VehicleLootInventoryEntityModel(int id, VehicleLootEntityInventoryModel serverModel)
		: base(0)
	{
	}
}
