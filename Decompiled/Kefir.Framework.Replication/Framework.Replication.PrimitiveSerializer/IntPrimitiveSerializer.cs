using Framework.Core.BinaryStream;
using Framework.Value.Stream;
using Framework.Value.Values;

namespace Framework.Replication.PrimitiveSerializer;

public class IntPrimitiveSerializer : BoundedPrimitiveSerializer<int>
{
	public IntPrimitiveSerializer(int minValue, int maxValue)
		: base(0, 0)
	{
	}

	public override void WriteBinary(int value, IBinaryWriteStream stream)
	{
	}

	public override bool TryReadBinary(IBinaryReadStream stream, out int value)
	{
		value = default;
		return false;
	}

	public override void WriteValue(int value, IStream stream)
	{
	}

	public override bool TryReadValue(IValue rawValue, out int value)
	{
		value = default;
		return false;
	}
}
