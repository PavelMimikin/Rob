using Game.Battle.EntityModel;
using Models.Models.BuyerEntityInventory;

namespace Game.Battle.Entities.BuyerEntity;

public class BuyerInventoryEntityModel : Game.Battle.EntityModel.EntityModel
{
	public BuyerEntityInventoryModel ServerModel { get; }

	public BuyerInventoryEntityModel(int id, BuyerEntityInventoryModel serverModel)
		: base(0)
	{
	}
}
