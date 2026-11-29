using Framework.Core.BinaryStream;

namespace Framework.Rpc.Serializer;

public class ShortSerializer : ISerializer<short>
{
	public void Put(short value, IBinaryWriteStream stream)
	{
	}

	public bool TryGet(IBinaryReadStream stream, out short value)
	{
		value = default;
		return false;
	}
}
