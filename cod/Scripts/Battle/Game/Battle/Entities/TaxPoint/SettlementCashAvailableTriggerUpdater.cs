using Core.Updater;
using Framework.Core.Now;
using Models.Models.SettlementCash;

namespace Game.Battle.Entities.TaxPoint
{
	public class SettlementCashAvailableTriggerUpdater : IUpdater
	{
		private readonly SettlementCashModel _settlementCashModel;

		private readonly SettlementCashEntityModel _entity;

		private readonly INow _now;

		private bool _wasLocked;

		public SettlementCashAvailableTriggerUpdater(SettlementCashEntityModel entity, INow now)
		{
		}

		public void Update()
		{
		}
	}
}
