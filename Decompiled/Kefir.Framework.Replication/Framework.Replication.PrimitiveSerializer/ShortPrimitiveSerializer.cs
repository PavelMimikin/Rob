using Framework.Core.BinaryStream;
using Framework.Value.Stream;
using Framework.Value.Values;

namespace Framework.Replication.PrimitiveSerializer;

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
		value = default;
		return false;
	}

	public override void WriteValue(short value, IStream stream)
	{
	}

	public override bool TryReadValue(IValue rawValue, out short value)
	{
		value = default;
		return false;
	}
}
