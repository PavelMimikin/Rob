using System;
using System.Buffers;
using Framework.Ecs.Message;

namespace Framework.Ecs.MessageEncoder;

public interface IMessageEncoder : IDisposable
{
	IMemoryOwner<byte> Encode(IMessage message);
}
