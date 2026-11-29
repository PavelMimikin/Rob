using Framework.Core.BinaryStream;
using Framework.Replication.Data;

namespace Framework.Replication.Serializer.Binary.Write;

public interface IWriteBinarySerializer
{
	void Write(IData data, IBinaryWriteStream stream);
}
