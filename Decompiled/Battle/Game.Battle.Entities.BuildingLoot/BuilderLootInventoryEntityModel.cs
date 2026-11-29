using Game.Battle.EntityModel;
using Models.Models.BuildingLootEntityInventory;

namespace Game.Battle.Entities.BuildingLoot;

public class BuilderLootInventoryEntityModel : Game.Battle.EntityModel.EntityModel
{
	public BuilderLootEntityInventoryModel ServerModel { get; }

	public BuilderLootInventoryEntityModel(int id, BuilderLootEntityInventoryModel serverModel)
		: base(0)
	{
	}
}
