namespace Framework.Replication.Provider.DataObserver.Set;

public struct ObservedNode<T>
{
	public T Item;

	public int Tick;

	public int Previous;

	public int Next;
}
