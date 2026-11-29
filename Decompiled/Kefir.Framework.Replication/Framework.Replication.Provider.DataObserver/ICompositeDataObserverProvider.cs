using System;
using Framework.Replication.DataObserver;

namespace Framework.Replication.Provider.DataObserver;

public interface ICompositeDataObserverProvider
{
	ReadOnlySpan<IDataObserverNode> Items { get; }
}
