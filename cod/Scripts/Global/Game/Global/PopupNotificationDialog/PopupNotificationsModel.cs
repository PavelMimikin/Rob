using System.Collections.Generic;

namespace Game.Global.PopupNotificationDialog
{
	public class PopupNotificationsModel
	{
		private readonly List<PopupNotification> _notifications;

		public bool TryGetFirstNotification(out PopupNotification model)
		{
			model = null;
			return false;
		}

		public void RemoveNotification(PopupNotification model)
		{
		}

		public void AddNotification(PopupNotification model)
		{
		}
	}
}
