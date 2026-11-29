using Game.Battle.EntityModel;
using Models.Models.LootObjectModel.Random;

namespace Game.Battle.Entities.Building.Models;

public class RandomLootEntityModel : Game.Battle.EntityModel.EntityModel
{
	public RandomLootObjectModel ServerModel { get; }

	public RandomLootEntityModel(RandomLootObjectModel serverModel)
		: base(0)
	{
	}
}
