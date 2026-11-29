using Framework.Core.BinaryStream;

namespace Framework.Rpc.Serializer;

public class FloatSerializer : ISerializer<float>
{
	public void Put(float value, IBinaryWriteStream stream)
	{
	}

	public bool TryGet(IBinaryReadStream stream, out float value)
	{
		value = default;
		return false;
	}
}
