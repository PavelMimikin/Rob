using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.Plot;
using Models.Models.MoneyWorkbenchModel;

namespace Game.Battle.Entities.Plot
{
	public class MoneyWorkbenchViewStateUpdater : UpdaterPoolItem, IUpdater
	{
		private MoneyWorkbenchView _view;

		private IMoneyWorkbenchModel _moneyWorkbenchModel;

		private ClientMoneyWorkbenchModel _clientMoneyWorkbenchModel;

		private bool _isWorking;

		public MoneyWorkbenchViewStateUpdater Init(MoneyWorkbenchView view, IMoneyWorkbenchModel moneyWorkbenchModel, ClientMoneyWorkbenchModel clientMoneyWorkbenchModel)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void UpdateWorkbenchView()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
