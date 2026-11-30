using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Models.ClientNotification;

namespace ClientCore.ReadClientNotificationSerializer
{
	public interface IReadClientNotificationSerializer
	{
		bool TryRead(IBinaryReadStream stream, ICollection<ClientNotification> notifications);
	}
}
