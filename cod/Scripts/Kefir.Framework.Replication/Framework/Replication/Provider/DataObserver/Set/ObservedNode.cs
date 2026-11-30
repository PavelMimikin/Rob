using System.Runtime.CompilerServices;

namespace Framework.Replication.Provider.DataObserver.Set
{
	public struct ObservedNode<T>
	{
		[System.Runtime.CompilerServices.Nullable(1)]
		public T Item;

		public int Tick;

		public int Previous;

		public int Next;
	}
}
