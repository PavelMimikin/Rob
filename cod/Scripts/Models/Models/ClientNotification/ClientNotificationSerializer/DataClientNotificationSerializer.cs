using Framework.Core.BinaryStream;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Serializer.Binary.Read;
using Framework.Replication.Serializer.Binary.Write;

namespace Models.ClientNotification.ClientNotificationSerializer
{
	public class DataClientNotificationSerializer<T> : ClientNotificationSerializer<T> where T : ClientNotification
	{
		private readonly IPrimitiveData<T> _data;

		private readonly IWriteBinarySerializer _writeBinarySerializer;

		private readonly IReadBinarySerializer _readBinarySerializer;

		public DataClientNotificationSerializer(byte index, IPrimitiveData<T> data)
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
