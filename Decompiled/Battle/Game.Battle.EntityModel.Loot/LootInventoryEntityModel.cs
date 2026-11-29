using Models.Models.LootEntityInventory;

namespace Game.Battle.EntityModel.Loot;

public class LootInventoryEntityModel : EntityModel
{
	public LootEntityInventoryModel ServerModel { get; }

	public LootInventoryEntityModel(int id, LootEntityInventoryModel serverModel)
		: base(0)
	{
	}
}
