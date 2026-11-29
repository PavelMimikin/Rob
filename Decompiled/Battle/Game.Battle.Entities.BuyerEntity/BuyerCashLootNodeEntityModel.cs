using Game.Battle.EntityModel;
using Game.Battle.Markers;
using Models.Models.CashLootNode;

namespace Game.Battle.Entities.BuyerEntity;

public class BuyerCashLootNodeEntityModel : Game.Battle.EntityModel.EntityModel
{
	public CashLootNodeModel ServerModel { get; }

	public TriggerFirstLookMarkerModel TriggerFirstLookMarkerModel { get; }

	public bool ContainsUserCash { get; set; }

	public float LastSaleTs { get; set; }

	public BuyerCashLootNodeEntityModel(int id, CashLootNodeModel serverModel)
		: base(0)
	{
	}
}
