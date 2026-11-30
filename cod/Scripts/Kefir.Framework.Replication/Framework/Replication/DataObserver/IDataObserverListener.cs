using System.Runtime.CompilerServices;

namespace Framework.Replication.DataObserver
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface IDataObserverListener
	{
		void Notify(IDataObserver observer);
	}
}
