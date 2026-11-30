using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.Plot;
using Game.Shared.Models;

namespace Game.Battle.Entities.Plot.Dialog
{
	public class MoneyLaunderingTabsUpdater : UpdaterPoolItem, IUpdater
	{
		private MoneyLaunderingDialogView _view;

		private ClientMoneyWorkbenchModel _clientMoneyWorkbenchModel;

		private GlobalUISoundModel _uiSoundModel;

		public MoneyLaunderingTabsUpdater Init(MoneyLaunderingDialogView view, ClientMoneyWorkbenchModel clientMoneyWorkbenchModel, GlobalUISoundModel uiSoundModel)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void SetState(MoneyLaunderingDialogView.TabsState tabState)
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
