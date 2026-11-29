using Framework.Replication.Data;
using Framework.Replication.DataObserver;
using Framework.Replication.DataObserverBuilder;

namespace Framework.Replication.Provider.DataObserver.Dictionary;

public class ObservedNode<T> : IDataObserverListener where T : notnull
{
	private readonly IObservedNodeListener<T> _listener;

	public readonly T Key;

	public readonly IDataObserver Observer;

	public ObservedNode<T>? Previous { get; set; }

	public ObservedNode<T>? Next { get; set; }

	public ObservedNode(IObservedNodeListener<T> listener, T key, IData data, IDataObserverBuilder observerBuilder)
	{
	}

	void IDataObserverListener.Notify(IDataObserver observer)
	{
	}
}
