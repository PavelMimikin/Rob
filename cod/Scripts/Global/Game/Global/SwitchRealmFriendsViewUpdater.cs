using System.Collections.Generic;
using Core.Pool;
using Core.Updater;
using Game.Steam;
using Game.UI;

namespace Game.Global
{
	public class SwitchRealmFriendsViewUpdater : UpdaterPoolItem, IUpdater
	{
		private static readonly List<SteamFriend> _emptyFriends;

		private ISteamAdapter _steamAdapter;

		private PointerItemsModel<SteamFriend> _friendTooltipItems;

		private PointerItemsModel<List<SteamFriend>> _moreFriendsTooltipItems;

		private RealmEntry _realm;

		private SwitchRealmFriendsView _view;

		private int _friendsVersion;

		public SwitchRealmFriendsViewUpdater Init(ISteamAdapter steamAdapter, PointerItemsModel<SteamFriend> friendTooltipItems, PointerItemsModel<List<SteamFriend>> moreFriendsTooltipItems, RealmEntry realm, SwitchRealmFriendsView view)
		{
			return null;
		}

		protected override void OnUpdate()
		{
		}

		private void UpdateFriends(List<SteamFriend> friends)
		{
		}

		protected override void Dispose()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
