using Framework.Replication.Data;
using Framework.Value.Values;

namespace Framework.Replication.Serializer.Value.Read;

public interface IReadValueSerializer
{
	bool Read(IData data, IValue value);
}
