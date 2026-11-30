using Core.Updater;
using Game.Global.Clan.ClanInvitePopup;
using Game.Global.PoliceReinforcementInvitePopup;

namespace Game.Global.PopupNotificationDialog
{
	public class PopupNotificationDialogModelUpdater : IUpdater
	{
		private readonly PopupNotificationDialogModel _popupNotificationDialogModel;

		private readonly PopupNotificationsModel _popupNotificationsModel;

		private readonly ClanInvitePopupModel _clanInvitePopupModel;

		private readonly PoliceReinforcementInvitePopupModel _policeReinforcementInvitePopupModel;

		private PopupNotification _lastNotification;

		public PopupNotificationDialogModelUpdater(GlobalModel globalModel)
		{
		}

		public void Update()
		{
		}
	}
}
