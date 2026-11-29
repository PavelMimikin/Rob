using Framework.Core.BinaryStream;

namespace Framework.Rpc.Serializer;

public class LongSerializer : ISerializer<long>
{
	public void Put(long value, IBinaryWriteStream stream)
	{
	}

	public bool TryGet(IBinaryReadStream stream, out long value)
	{
		value = default;
		return false;
	}
}
