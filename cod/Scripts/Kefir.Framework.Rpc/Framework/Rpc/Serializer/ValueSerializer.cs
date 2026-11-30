using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Framework.Core.BinaryStream;
using Framework.Value.Format;
using Framework.Value.Values;

namespace Framework.Rpc.Serializer
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class ValueSerializer : ISerializer<IValue>
	{
		private readonly IFormat _format;

		private readonly ArrayBufferWriter<byte> _buffer;

		public ValueSerializer(IFormat format)
		{
		}

		public void Put(IValue value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, [MaybeNullWhen(false)] out IValue value)
		{
			value = null;
			return false;
		}
	}
}
