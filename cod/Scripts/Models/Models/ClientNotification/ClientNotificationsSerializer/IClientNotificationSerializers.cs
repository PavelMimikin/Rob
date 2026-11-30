using Framework.Core.BinaryStream;

namespace Models.ClientNotification.ClientNotificationsSerializer
{
	public interface IClientNotificationSerializers
	{
		void Encode(IBinaryWriteStream stream, ClientNotification notification);

		bool TryDecode(IBinaryReadStream stream, out ClientNotification notification);
	}
}
