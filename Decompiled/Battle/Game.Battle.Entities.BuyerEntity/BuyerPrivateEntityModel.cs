using Game.Battle.EntityModel;
using Models.Models.Buyer;

namespace Game.Battle.Entities.BuyerEntity;

public class BuyerPrivateEntityModel : Game.Battle.EntityModel.EntityModel
{
	public BuyerModel BuyerModel { get; }

	public BuyerPrivateEntityModel(int entityId, BuyerModel buyerModel)
		: base(0)
	{
	}
}
