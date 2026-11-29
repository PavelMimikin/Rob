using Framework.Core.BinaryStream;
using Framework.Core.Unit;

namespace Framework.Rpc.Serializer;

public class UnitSerializer : ISerializer<Unit>
{
	public void Put(Unit value, IBinaryWriteStream stream)
	{
	}

	public bool TryGet(IBinaryReadStream stream, out Unit value)
	{
		value = default;
		return false;
	}
}
