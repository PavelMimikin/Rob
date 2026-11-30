using Game.Global.PopupNotificationDialog;
using Game.Shared.Models.Screens;

namespace Game.Global.PoliceReinforcementInvitePopup
{
	public class PoliceReinforcementInvitePopupModel : ScreenModel
	{
		public PopupNotification.PoliceReinforcement Notification { get; private set; }

		public void Open(PopupNotification.PoliceReinforcement notification)
		{
		}

		public void Close()
		{
		}
	}
}
