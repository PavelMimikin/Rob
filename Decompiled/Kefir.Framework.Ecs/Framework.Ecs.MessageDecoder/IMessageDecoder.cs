using System;
using System.Diagnostics.CodeAnalysis;
using Framework.Ecs.Message;

namespace Framework.Ecs.MessageDecoder;

public interface IMessageDecoder
{
	bool TryDecode(ReadOnlyMemory<byte> memory, [MaybeNullWhen(false)] out IMessage message);
}
