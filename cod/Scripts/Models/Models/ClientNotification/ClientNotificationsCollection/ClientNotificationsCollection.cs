using System.Collections.Generic;

namespace Models.ClientNotification.ClientNotificationsCollection
{
	public class ClientNotificationsCollection : IClientNotificationsCollection
	{
		private readonly List<ClientNotification> _notifications;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public ClientNotification this[int index]
		{
			get
			{
				return null;
			}
		}

		public void Add(ClientNotification notification)
		{
		}

		public void Clear()
		{
		}
	}
}
