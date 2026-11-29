using Framework.Core.BinaryStream;

namespace Framework.Rpc.Serializer;

public class ByteSerializer : ISerializer<byte>
{
	public void Put(byte value, IBinaryWriteStream stream)
	{
	}

	public bool TryGet(IBinaryReadStream stream, out byte value)
	{
		value = default;
		return false;
	}
}
