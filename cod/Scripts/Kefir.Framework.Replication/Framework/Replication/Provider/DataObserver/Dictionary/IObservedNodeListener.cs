using System.Runtime.CompilerServices;

namespace Framework.Replication.Provider.DataObserver.Dictionary
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface IObservedNodeListener<T>
	{
		void Notify(ObservedNode<T> node);
	}
}
