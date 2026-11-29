using Framework.Core.BinaryStream;
using Framework.Value.Stream;
using Framework.Value.Values;

namespace Framework.Replication.PrimitiveSerializer;

public class DoublePrimitiveSerializer : IPrimitiveSerializer<double>
{
	public void WriteBinary(double value, IBinaryWriteStream stream)
	{
	}

	public bool TryReadBinary(IBinaryReadStream stream, out double value)
	{
		value = default;
		return false;
	}

	public void WriteValue(double value, IStream stream)
	{
	}

	public bool TryReadValue(IValue rawValue, out double value)
	{
		value = default;
		return false;
	}
}
