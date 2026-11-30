using ClientCore.Time;
using Core.Updater;
using Game.Battle.EntityModel.SettlementCash;
using Game.Locations;
using Models.Models.SettlementCash;

namespace Game.Battle.Entities.TaxPoint
{
	public class TaxCashPileStateUpdater : IUpdater
	{
		private readonly TaxCashView _view;

		private readonly SettlementCashModel _taxCashModel;

		private readonly TimeModel _time;

		private LootNodeState _lastState;

		public TaxCashPileStateUpdater(TaxCashView view, SettlementCashModel taxCashModel, TimeModel time)
		{
		}

		public void Update()
		{
		}

		private int GetTaxCashIndexByAmount(int amount, int[] taxCashPileSizeIntervals)
		{
			return 0;
		}
	}
}
