using System.Collections.Generic;
using Models.ClientNotification;

namespace Game.Global.RegionUserNotification
{
	public class RegionUserNotificationModel
	{
		private readonly Queue<ClientNotification> _notifications;

		public bool HasNotification
		{
			get
			{
				return false;
			}
		}

		public void AddNotifications(IEnumerable<ClientNotification> notifications)
		{
		}

		public ClientNotification GetNotification()
		{
			return null;
		}
	}
}
