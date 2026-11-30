using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Framework.Ecs.Message;
using Framework.Replication.Serializer.Binary.Read;

namespace Framework.Ecs.MessageDecoder
{
	public class MessageDecoder : IMessageDecoder
	{
		[global::System.Runtime.CompilerServices.Nullable(1)]
		private readonly Func<string, IMessage> _factory;

		[global::System.Runtime.CompilerServices.Nullable(1)]
		private readonly IReadBinarySerializer _serializer;

		[global::System.Runtime.CompilerServices.NullableContext(1)]
		public MessageDecoder(Func<string, IMessage> factory, IReadBinarySerializer serializer)
		{
		}

		public bool TryDecode(ReadOnlyMemory<byte> memory, [global::System.Runtime.CompilerServices.Nullable(1)][MaybeNullWhen(false)] out IMessage message)
		{
			message = null;
			return false;
		}
	}
}
