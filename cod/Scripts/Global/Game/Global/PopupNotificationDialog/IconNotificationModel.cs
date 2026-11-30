using System.Collections.Generic;
using UnityEngine.Localization;

namespace Game.Global.PopupNotificationDialog
{
	public class IconNotificationModel
	{
		private readonly Queue<LocalizedString> _notificationMessages;

		public int Count { get; set; }

		public bool HasQueuedNotifications
		{
			get
			{
				return false;
			}
		}

		public void AddNotificationMessage(LocalizedString notificationString)
		{
		}

		public LocalizedString GetNotificationMessage()
		{
			return null;
		}
	}
}
