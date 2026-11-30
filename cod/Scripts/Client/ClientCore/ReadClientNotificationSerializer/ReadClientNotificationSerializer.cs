using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Models.ClientNotification;
using Models.ClientNotification.ClientNotificationsSerializer;

namespace ClientCore.ReadClientNotificationSerializer
{
	public class ReadClientNotificationSerializer : IReadClientNotificationSerializer
	{
		private readonly IClientNotificationSerializers _clientNotificationSerializers;

		public ReadClientNotificationSerializer(IClientNotificationSerializers clientNotificationSerializers)
		{
		}

		public bool TryRead(IBinaryReadStream stream, ICollection<ClientNotification> notifications)
		{
			return false;
		}
	}
}
