using System.Runtime.CompilerServices;

namespace Framework.Replication.Provider.DataObserver.Dictionary
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	[IsReadOnly]
	public struct RemovedKey<T>
	{
		public readonly T Key;

		public readonly int Tick;

		public RemovedKey(T key, int tick)
		{
			Key = default(T);
			Tick = 0;
		}
	}
}
