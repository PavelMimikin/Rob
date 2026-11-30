using Framework.Core.BinaryStream;

namespace Models.ClientNotification.ClientNotificationSerializer
{
	public class NoDataClientNotificationSerializer<T> : ClientNotificationSerializer<T> where T : ClientNotification, new()
	{
		private readonly T _notification;

		public NoDataClientNotificationSerializer(byte index)
			: base((byte)0)
		{
		}

		public override void Encode(IBinaryWriteStream stream, T notification)
		{
		}

		public override bool Decode(IBinaryReadStream stream, out T notification)
		{
			notification = null;
			return false;
		}
	}
}
