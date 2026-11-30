using System.Runtime.CompilerServices;
using Framework.Core.BinaryStream;
using Framework.Value.Stream;
using Framework.Value.Values;

namespace Framework.Replication.PrimitiveSerializer
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class BytePrimitiveSerializer : BoundedPrimitiveSerializer<byte>
	{
		public BytePrimitiveSerializer(byte minValue, byte maxValue)
			: base((byte)0, (byte)0)
		{
		}

		public override void WriteBinary(byte value, IBinaryWriteStream stream)
		{
		}

		public override bool TryReadBinary(IBinaryReadStream stream, out byte value)
		{
			value = default(byte);
			return false;
		}

		public override void WriteValue(byte value, IStream stream)
		{
		}

		public override bool TryReadValue(IValue rawValue, out byte value)
		{
			value = default(byte);
			return false;
		}
	}
}
