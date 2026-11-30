using Core.Updater;
using Framework.Core.Now;
using Game.Shared.Models.Screens;
using Models.Models.SettlementCash;

namespace Game.Battle.Taxes.Dialog
{
	public class CloseTaxDialogOnCashLockUpdater : IUpdater
	{
		private readonly SettlementCashModel _settlementCashModel;

		private readonly IScreenModel _screenModel;

		private readonly INow _now;

		public CloseTaxDialogOnCashLockUpdater(SettlementCashModel settlementCashModel, IScreenModel screenModel, INow now)
		{
		}

		public void Update()
		{
		}
	}
}
