using Content;
using Core;
using Core.Updater;
using Game.Global;
using Game.Global.UI;
using Game.Global.Ui;
using Game.Shared.Models;

namespace Game.Battle.DirtyCash
{
	public class DirtyCashViewUpdater : IUpdater
	{
		private readonly DirtyCashModel _dirtyCashModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly MoneyView _dirtyCashView;

		private readonly MoneyViewUpdater _moneyUpdater;

		private MoneyView.LoadingState _wasLoadingState;

		private bool _wasHasAmount;

		public DirtyCashViewUpdater(DirtyCashModel dirtyCashModel, GlobalUISoundModel uiSoundModel, IComponentInstantiateContent<ResourcePopupView> resourcePopupContent, MoneyView dirtyCashView, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateLoadingState()
		{
		}

		private void UpdateChangedAmount()
		{
		}
	}
}
