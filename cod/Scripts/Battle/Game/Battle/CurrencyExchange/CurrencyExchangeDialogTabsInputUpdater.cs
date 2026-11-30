using Core;
using Core.Pool;
using Core.Updater;
using Game.Global;
using Game.Shared.Models;

namespace Game.Battle.CurrencyExchange
{
	public class CurrencyExchangeDialogTabsInputUpdater : IUpdater
	{
		private readonly CurrencyExchangeDialogModel _dialogModel;

		private readonly TabData<CurrencyExchangeDialogView.Tab> _currentTab;

		private readonly TabData<CurrencyExchangeDialogView.GraphTab> _currentGraphTab;

		private readonly IUpdater[] _updaters;

		public CurrencyExchangeDialogTabsInputUpdater(CurrencyExchangeDialogModel dialogModel, CurrencyExchangeDialogView dialogView, GlobalUISoundModel uiSoundModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
