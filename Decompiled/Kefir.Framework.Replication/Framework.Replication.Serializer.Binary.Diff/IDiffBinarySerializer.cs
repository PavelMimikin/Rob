using Framework.Core.BinaryStream;
using Framework.Replication.DataObserver;

namespace Framework.Replication.Serializer.Binary.Diff;

public interface IDiffBinarySerializer
{
	bool Diff(IDataObserverNode observer, IBinaryWriteStream stream, int sinceTick);
}
