using System.Runtime.CompilerServices;
using Framework.Replication.DataObserver;

namespace Framework.Replication.Provider.DataObserver
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface IListDataObserverProvider
	{
		int Capacity { get; }

		int Count { get; }

		IDataObserverNode this[int index] { get; }

		int KeptCount(int sinceTick);
	}
}
