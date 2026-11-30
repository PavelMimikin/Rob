using Game.Global.PopupNotificationDialog;
using Game.Shared.Models.Screens;

namespace Game.Global.Clan.ClanInvitePopup
{
	public class ClanInvitePopupModel : ScreenModel
	{
		public PopupNotification.Clan Notification { get; private set; }

		public void Open(PopupNotification.Clan notification)
		{
		}

		public void Close()
		{
		}
	}
}
