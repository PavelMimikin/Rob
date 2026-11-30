using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.Plot;
using Models.Models.MoneyWorkbenchModel;

namespace Game.Battle.Entities.Plot.Dialog
{
	public class MoneyWorkbenchSoundUpdater : UpdaterPoolItem, IUpdater
	{
		private MoneyWorkbenchView _view;

		private MoneyWorkbenchViewDescription _viewDescription;

		private IMoneyWorkbenchModel _moneyWorkbenchModel;

		private ClientMoneyWorkbenchModel _clientMoneyWorkbenchModel;

		private bool _isSoundActive;

		public MoneyWorkbenchSoundUpdater Init(MoneyWorkbenchView view, MoneyWorkbenchViewDescription viewDescription, IMoneyWorkbenchModel moneyWorkbenchModel, PlotEntityModel plotEntityModel)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void StopSounds()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
