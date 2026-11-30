using System.Runtime.CompilerServices;
using Framework.Core.BinaryStream;
using Framework.Replication.DataObserver;

namespace Framework.Replication.Serializer.Binary.Diff
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface IDiffBinarySerializer
	{
		bool Diff(IDataObserverNode observer, IBinaryWriteStream stream, int sinceTick);
	}
}
