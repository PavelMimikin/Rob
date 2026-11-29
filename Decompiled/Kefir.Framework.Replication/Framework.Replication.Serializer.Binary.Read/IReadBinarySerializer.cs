using Framework.Core.BinaryStream;
using Framework.Replication.Data;

namespace Framework.Replication.Serializer.Binary.Read;

public interface IReadBinarySerializer
{
	bool Read(IData data, IBinaryReadStream stream);
}
