using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Framework.Core.BinaryStream;
using Framework.Value.Stream;
using Framework.Value.Values;

namespace Framework.Replication.PrimitiveSerializer
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1 })]
	public class ByteArrayPrimitiveSerializer : SequencePrimitiveSerializer<byte[]>
	{
		public ByteArrayPrimitiveSerializer(int maxLength)
			: base(0)
		{
		}

		public override void WriteBinary(byte[] value, IBinaryWriteStream stream)
		{
		}

		public override bool TryReadBinary(IBinaryReadStream stream, [MaybeNullWhen(false)] out byte[] value)
		{
			value = null;
			return false;
		}

		public override void WriteValue(byte[] value, IStream stream)
		{
		}

		public override bool TryReadValue(IValue rawValue, [MaybeNullWhen(false)] out byte[] value)
		{
			value = null;
			return false;
		}
	}
}
