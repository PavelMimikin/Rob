using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Framework.Ecs.Message;

namespace Framework.Ecs.MessageDecoder
{
	public interface IMessageDecoder
	{
		bool TryDecode(ReadOnlyMemory<byte> memory, [global::System.Runtime.CompilerServices.Nullable(1)][MaybeNullWhen(false)] out IMessage message);
	}
}
