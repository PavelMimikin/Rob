using Framework.Core.BinaryStream;

namespace Framework.Rpc.Serializer;

public class DoubleSerializer : ISerializer<double>
{
	public void Put(double value, IBinaryWriteStream stream)
	{
	}

	public bool TryGet(IBinaryReadStream stream, out double value)
	{
		value = default;
		return false;
	}
}
