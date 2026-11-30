using System.Runtime.CompilerServices;
using Framework.Core.BinaryStream;
using Framework.Value.Stream;
using Framework.Value.Values;

namespace Framework.Replication.PrimitiveSerializer
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class ShortPrimitiveSerializer : BoundedPrimitiveSerializer<short>
	{
		public ShortPrimitiveSerializer(short minValue, short maxValue)
			: base((short)0, (short)0)
		{
		}

		public override void WriteBinary(short value, IBinaryWriteStream stream)
		{
		}

		public override bool TryReadBinary(IBinaryReadStream stream, out short value)
		{
			value = default(short);
			return false;
		}

		public override void WriteValue(short value, IStream stream)
		{
		}

		public override bool TryReadValue(IValue rawValue, out short value)
		{
			value = default(short);
			return false;
		}
	}
}
