using System.Runtime.CompilerServices;
using Framework.Core.BinaryStream;

namespace Models.ClientNotification.ClientNotificationSerializer
{
	public abstract class ClientNotificationSerializer<T> : IClientNotificationSerializer<T>, IClientNotificationHeader, IClientNotificationEncoder<T>, IClientNotificationDecoder<T> where T : ClientNotification
	{
		[CompilerGenerated]
		private readonly byte _003CIndex_003Ek__BackingField;

		public byte Index
		{
			[CompilerGenerated]
			get
			{
				return _003CIndex_003Ek__BackingField;
			}
		}

		protected ClientNotificationSerializer(byte index)
		{
		}

		public abstract void Encode(IBinaryWriteStream stream, T notification);

		public abstract bool Decode(IBinaryReadStream stream, out T notification);
	}
}
