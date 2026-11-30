using System;
using System.Runtime.CompilerServices;
using Framework.Core.BinaryStream;
using Framework.Replication.Data;
using Framework.Replication.Serializer.Binary.Read;
using Framework.Replication.Serializer.Binary.Write;

namespace Framework.Rpc.Serializer
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class DataSerializer<T> : ISerializer<T> where T : IData
	{
		private static readonly WriteBinarySerializer _writeBinarySerializer;

		private static readonly FromBinarySerializer _readBinarySerializer;

		private readonly Func<T> _factory;

		public DataSerializer(Func<T> factory)
		{
		}

		public void Put(T value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out T value)
		{
			value = default(T);
			return false;
		}
	}
}
