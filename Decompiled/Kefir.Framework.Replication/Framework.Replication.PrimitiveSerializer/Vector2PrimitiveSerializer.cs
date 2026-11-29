using System.Numerics;
using Framework.Core.BinaryStream;
using Framework.Value.Stream;
using Framework.Value.Values;

namespace Framework.Replication.PrimitiveSerializer;

public class Vector2PrimitiveSerializer : IPrimitiveSerializer<Vector2>
{
	public void WriteBinary(Vector2 value, IBinaryWriteStream stream)
	{
	}

	public bool TryReadBinary(IBinaryReadStream stream, out Vector2 value)
	{
		value = default;
		return false;
	}

	public void WriteValue(Vector2 value, IStream stream)
	{
	}

	public bool TryReadValue(IValue rawValue, out Vector2 value)
	{
		value = default;
		return false;
	}
}
