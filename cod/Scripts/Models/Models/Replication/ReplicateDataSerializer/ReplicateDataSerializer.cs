using Framework.Core.BinaryStream;
using Framework.Replication.Data;
using Framework.Replication.Serializer.Binary.Read;
using Framework.Replication.Serializer.Binary.Write;

namespace Models.Replication.ReplicateDataSerializer
{
	public class ReplicateDataSerializer : IReplicateDataSerializer
	{
		private readonly IWriteBinarySerializer _writeSerializer;

		private readonly IReadBinarySerializer _readSerializer;

		private readonly IPooledBinaryWriteStream _writeStream;

		public byte[] Get(IData data)
		{
			return null;
		}

		public bool Update(IData data, byte[] bytes)
		{
			return false;
		}
	}
}
