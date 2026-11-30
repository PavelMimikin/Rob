using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.DataObserver;

namespace Framework.Replication.DataObserverBuilder
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface IDataObserverBuilder
	{
		IDataObserver Build(IData data, [System.Runtime.CompilerServices.Nullable(2)] IDataObserverListener listener = null);
	}
}
