using Core.Updater;
using Game.Steam;

namespace Game.Global
{
	public class SwitchRealmFriendsUpdater : IUpdater
	{
		private readonly SwitchRealmDialogModel _switchRealmDialog;

		private readonly SwitchRealmDialogView _view;

		private readonly ISteamAdapter _steamAdapter;

		private readonly string _region;

		private int _friendsVersion;

		public SwitchRealmFriendsUpdater(SwitchRealmDialogModel switchRealmDialog, SwitchRealmDialogView view, ISteamAdapter steamAdapter, string region)
		{
		}

		public void Update()
		{
		}

		private void UpdateStateGroup(bool hasFriendsInRegion)
		{
		}

		private void UpdateFilterToggle(bool hasFriendsInRegion)
		{
		}

		private bool HasFriendsInRegion()
		{
			return false;
		}
	}
}
