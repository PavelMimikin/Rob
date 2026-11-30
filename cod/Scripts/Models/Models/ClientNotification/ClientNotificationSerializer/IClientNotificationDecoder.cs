using Framework.Core.BinaryStream;

namespace Models.ClientNotification.ClientNotificationSerializer
{
	public interface IClientNotificationDecoder<T> where T : ClientNotification
	{
		bool Decode(IBinaryReadStream stream, out T notification);
	}
}
