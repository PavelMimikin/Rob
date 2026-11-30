using Core.Updater;
using Game.Global.PlayerPrefsFile;
using Game.Global.UI.SideMenu.Dialog.View;
using Game.Global.Ui.SideMenu.Dialog;

namespace Game.Global.UI.SideMenu.Dialog.Updaters
{
	public class SideMenuViewUpdater : IUpdater
	{
		private readonly SideMenuDialogScreenModel _dialogModel;

		private readonly ButtonsView _buttonsView;

		private readonly UnlockedSkinsPrefsModel _unlockedSkinsPrefsModel;

		private readonly PlayerPrefsModel _playerPrefsModel;

		private bool _isCodexIndicatorActive;

		private bool _isReputationIndicatorActive;

		private bool _isMailIndicatorActive;

		private bool _isVendorTreeIndicatorActive;

		private int _unlockedSkins;

		public SideMenuViewUpdater(SideMenuDialogScreenModel dialogModel, ButtonsView buttonsView, UnlockedSkinsPrefsModel unlockedSkinsPrefsModel, PlayerPrefsModel playerPrefsModel)
		{
		}

		public void Update()
		{
		}

		private void ResolveCodexIndicator()
		{
		}

		private void ResolveReputatuionIndicator()
		{
		}

		private void ResolveUnlockedSkinsIndicator(bool force = false)
		{
		}

		private void ResolveVendorTreeIndicator(bool force = false)
		{
		}
	}
}
