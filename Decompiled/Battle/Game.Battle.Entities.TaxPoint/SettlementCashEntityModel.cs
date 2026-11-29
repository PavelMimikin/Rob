using Game.Battle.EntityModel;
using Game.Battle.Markers;
using Models.Models.SettlementCash;

namespace Game.Battle.Entities.TaxPoint;

public class SettlementCashEntityModel : IEntityModel
{
	public int Id { get; }

	public SettlementCashModel ServerModel { get; }

	public TriggerFirstLookMarkerModel TriggerFirstLookMarkerModel { get; }

	public SettlementCashEntityModel(int id, SettlementCashModel serverModel)
	{
	}
}
