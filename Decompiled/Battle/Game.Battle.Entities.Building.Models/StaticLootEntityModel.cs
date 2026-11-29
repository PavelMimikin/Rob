using Game.Battle.EntityModel;
using Models.Models.LootObjectModel.Static;

namespace Game.Battle.Entities.Building.Models;

public class StaticLootEntityModel : Game.Battle.EntityModel.EntityModel
{
	public StaticLootObjectModel ServerModel { get; }

	public StaticLootEntityModel(StaticLootObjectModel serverModel)
		: base(0)
	{
	}
}
