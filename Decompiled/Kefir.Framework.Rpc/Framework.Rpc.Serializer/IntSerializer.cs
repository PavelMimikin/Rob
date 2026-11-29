using Framework.Core.BinaryStream;

namespace Framework.Rpc.Serializer;

public class IntSerializer : ISerializer<int>
{
	public void Put(int value, IBinaryWriteStream stream)
	{
	}

	public bool TryGet(IBinaryReadStream stream, out int value)
	{
		value = default;
		return false;
	}
}
