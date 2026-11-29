using Framework.Replication.Data;
using Framework.Replication.DataObserver;

namespace Framework.Replication.DataObserverBuilder;

public interface IDataObserverBuilder
{
	IDataObserver Build(IData data, IDataObserverListener? listener = null);
}
