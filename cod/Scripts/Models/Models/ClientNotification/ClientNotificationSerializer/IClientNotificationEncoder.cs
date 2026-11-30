using Framework.Core.BinaryStream;

namespace Models.ClientNotification.ClientNotificationSerializer
{
	public interface IClientNotificationEncoder<in T> where T : ClientNotification
	{
		void Encode(IBinaryWriteStream stream, T notification);
	}
}
