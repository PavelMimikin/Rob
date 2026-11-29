using Framework.Replication.Data;
using Framework.Value.Stream;

namespace Framework.Replication.Serializer.Stream.Write;

public interface IWriteStreamSerializer
{
	void Write(IData data, IStream stream);
}
