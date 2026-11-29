using System;
using System.Buffers;
using Framework.Core.BinaryStream;
using Framework.Ecs.Message;
using Framework.Replication.Serializer.Binary.Write;

namespace Framework.Ecs.MessageEncoder;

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
