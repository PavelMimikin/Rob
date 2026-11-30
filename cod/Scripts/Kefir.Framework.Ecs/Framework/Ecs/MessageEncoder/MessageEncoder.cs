using System;
using System.Buffers;
using System.Runtime.CompilerServices;
using Framework.Core.BinaryStream;
using Framework.Ecs.Message;
using Framework.Replication.Serializer.Binary.Write;

namespace Framework.Ecs.MessageEncoder
{
	[global::System.Runtime.CompilerServices.NullableContext(1)]
	[global::System.Runtime.CompilerServices.Nullable(0)]
	public class MessageEncoder : IMessageEncoder, IDisposable
	{
		private readonly IPooledBinaryWriteStream _stream;

		private readonly IWriteBinarySerializer _serializer;

		public MessageEncoder(IWriteBinarySerializer serializer)
		{
		}

		public IMemoryOwner<byte> Encode(IMessage message)
		{
			return null;
		}

		public void Dispose()
		{
		}
	}
}
