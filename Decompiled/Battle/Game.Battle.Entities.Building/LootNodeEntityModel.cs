using Game.Battle.EntityModel;
using Models.Models.LootNode;

namespace Game.Battle.Entities.Building;

public class LootNodeEntityModel : Game.Battle.EntityModel.EntityModel
{
	public LootNodeModel ServerModel { get; }

	public LootNodeEntityModel(LootNodeModel serverModel)
		: base(0)
	{
	}
}
