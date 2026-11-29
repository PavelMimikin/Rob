using Models.Models.FurnitureLootEntityInventory;

namespace Game.Battle.EntityModel.FurnitureLoot;

public class FurnitureLootInventoryEntityModel : EntityModel
{
	public FurnitureLootEntityInventoryModel ServerModel { get; }

	public FurnitureLootInventoryEntityModel(int id, FurnitureLootEntityInventoryModel serverModel)
		: base(0)
	{
	}
}
