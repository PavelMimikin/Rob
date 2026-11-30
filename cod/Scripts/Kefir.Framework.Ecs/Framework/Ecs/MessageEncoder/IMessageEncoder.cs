using System;
using System.Buffers;
using System.Runtime.CompilerServices;
using Framework.Ecs.Message;

namespace Framework.Ecs.MessageEncoder
{
	public interface IMessageEncoder : IDisposable
	{
		[global::System.Runtime.CompilerServices.NullableContext(1)]
		IMemoryOwner<byte> Encode(IMessage message);
	}
}
