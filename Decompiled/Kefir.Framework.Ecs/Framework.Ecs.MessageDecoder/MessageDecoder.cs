using System;
using System.Diagnostics.CodeAnalysis;
using Framework.Ecs.Message;
using Framework.Replication.Serializer.Binary.Read;

namespace Framework.Ecs.MessageDecoder;

public class MessageDecoder : IMessageDecoder
{
	private readonly Func<string, IMessage> _factory;

	private readonly IReadBinarySerializer _serializer;

	public MessageDecoder(Func<string, IMessage> factory, IReadBinarySerializer serializer)
	{
	}

	public bool TryDecode(ReadOnlyMemory<byte> memory, [MaybeNullWhen(false)] out IMessage message)
	{
		message = null;
		return false;
	}
}
