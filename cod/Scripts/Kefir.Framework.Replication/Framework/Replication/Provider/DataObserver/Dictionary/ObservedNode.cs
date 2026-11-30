using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.DataObserver;
using Framework.Replication.DataObserverBuilder;

namespace Framework.Replication.Provider.DataObserver.Dictionary
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class ObservedNode<T> : IDataObserverListener
	{
		private readonly IObservedNodeListener<T> _listener;

		public readonly T Key;

		public readonly IDataObserver Observer;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		public ObservedNode<T> Previous
		{
			get; [param: System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
			set;
		}

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		public ObservedNode<T> Next
		{
			get; [param: System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
			set;
		}

		public ObservedNode(IObservedNodeListener<T> listener, T key, IData data, IDataObserverBuilder observerBuilder)
		{
		}

		void IDataObserverListener.Notify(IDataObserver observer)
		{
		}
	}
}
