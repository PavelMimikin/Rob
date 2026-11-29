namespace Framework.Replication.Provider.DataObserver.Dictionary;

public interface IObservedNodeListener<T> where T : notnull
{
	void Notify(ObservedNode<T> node);
}
