using Framework.Core.BinaryStream;
using Framework.Replication.Data;
using Framework.Replication.Serializer.Binary.Read;

namespace ClientCore.DataUpdate
{
	public class DataUpdate : IDataUpdate
	{
		private readonly IBinaryReadStream _stream;

		private readonly IReadBinarySerializer _serializer;

		public DataUpdate(IBinaryReadStream stream, IReadBinarySerializer serializer)
		{
		}

		public void Apply(IData data)
		{
		}
	}
}
