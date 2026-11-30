using Game.Shared.Models.Screens;

namespace Game.Global.PopupNotificationDialog
{
	public class PopupNotificationDialogModel : ScreenModel
	{
		public PopupNotification.Default Notification { get; private set; }

		public void Open(PopupNotification.Default notification)
		{
		}

		public void Close()
		{
		}
	}
}
