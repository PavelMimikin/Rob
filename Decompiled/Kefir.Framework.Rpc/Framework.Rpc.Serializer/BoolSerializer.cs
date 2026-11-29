using Framework.Core.BinaryStream;

namespace Framework.Rpc.Serializer;

public class BoolSerializer : ISerializer<bool>
{
	public void Put(bool value, IBinaryWriteStream stream)
	{
	}

	public bool TryGet(IBinaryReadStream stream, out bool value)
	{
		value = default;
		return false;
	}
}
