using System.Runtime.CompilerServices;
using Framework.Replication.Data;

namespace Framework.Replication.Provider.Data
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface IListDataProvider<out T> where T : IData
	{
		int Capacity { get; }

		int Count { get; }

		T this[int index] { get; }

		event ListDataProviderAddedHandler<T> Added;

		event ListDataProviderRemovedHandler Removed;

		event ListDataProviderClearedHandler Cleared;

		T Add();

		void RemoveLast(int count);

		void Clear();
	}
}
