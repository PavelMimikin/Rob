using Core.Pool;
using Core.Updater;
using Models.Models.MoneyWorkbenchModel;

namespace Game.Battle.Entities.Plot
{
	public class MoneyWorkbenchPoopPileViewUpdater : UpdaterPoolItem, IUpdater
	{
		private MoneyWorkbenchView _view;

		private IMoneyWorkbenchModel _moneyWorkbench;

		public MoneyWorkbenchPoopPileViewUpdater Init(MoneyWorkbenchView view, IMoneyWorkbenchModel moneyWorkbench)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
