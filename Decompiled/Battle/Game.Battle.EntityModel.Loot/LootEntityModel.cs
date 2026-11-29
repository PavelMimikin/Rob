using Models.Models.LootModel;

namespace Game.Battle.EntityModel.Loot;

public class LootEntityModel : EntityModel
{
	public ILootModel ServerModel { get; }

	public LootClientModel ClientModel { get; }

	public LootEntityModel(int id, ILootModel serverModel)
		: base(0)
	{
	}
}
