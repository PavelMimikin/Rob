using Core.Updater;
using Game.Global.UI;
using UI;

namespace Game.Global
{
	public class SwitchRealmRefreshButtonRequestingStatusUpdater : IUpdater
	{
		private readonly LoadingView _loadingView;

		private readonly CompositeButtonView _refreshButton;

		private readonly SwitchRealmDialogModel _dialog;

		private bool? _isRequestingRefreshRealms;

		public SwitchRealmRefreshButtonRequestingStatusUpdater(LoadingView loadingView, CompositeButtonView refreshButton, SwitchRealmDialogModel dialog)
		{
		}

		public void Update()
		{
		}
	}
}
