using System.Collections.Generic;
using Core.Updater;
using Game.Global.UI.SliceScroll;
using Game.Steam;
using Game.UI;
using UI;

namespace Game.Global
{
	public class SwitchRealmFriendsTooltipInputUpdater : IUpdater
	{
		private readonly SwitchRealmFriendsTooltipModel _friendsTooltip;

		private readonly PointerItemsModel<SteamFriend> _friendTooltipItems;

		private readonly PointerItemsModel<List<SteamFriend>> _moreFriendsTooltipItems;

		private readonly SliceScrollView _scrollView;

		private readonly ISteamAdapter _steamAdapter;

		private int _friendsVersion;

		public SwitchRealmFriendsTooltipInputUpdater(SwitchRealmDialogModel switchRealmDialog, PointerItemsModel<SteamFriend> friendTooltipItems, PointerItemsModel<List<SteamFriend>> moreFriendsTooltipItems, SliceScrollView scrollView, ISteamAdapter steamAdapter)
		{
		}

		public void Update()
		{
		}

		private static bool IsTriggered(PointerButtonView button)
		{
			return false;
		}

		private void CloseTooltip()
		{
		}
	}
}
