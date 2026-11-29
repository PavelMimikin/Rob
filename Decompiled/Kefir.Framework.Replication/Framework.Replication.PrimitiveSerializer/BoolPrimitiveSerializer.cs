using Framework.Core.BinaryStream;
using Framework.Value.Stream;
using Framework.Value.Values;

namespace Framework.Replication.PrimitiveSerializer;

public class BoolPrimitiveSerializer : IPrimitiveSerializer<bool>
{
	public void WriteBinary(bool value, IBinaryWriteStream stream)
	{
	}

	public bool TryReadBinary(IBinaryReadStream stream, out bool value)
	{
		value = default;
		return false;
	}

	public void WriteValue(bool value, IStream stream)
	{
	}

	public bool TryReadValue(IValue rawValue, out bool value)
	{
		value = default;
		return false;
	}
}
