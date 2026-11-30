using System.Runtime.CompilerServices;
using Framework.Replication.Clock;
using Framework.Replication.Visitor.DataObserver;

namespace Framework.Replication.DataObserver
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public abstract class DataObserver : IDataObserver, IDataObserverNode
	{
		protected readonly IReplicationClock _clock;

		[System.Runtime.CompilerServices.Nullable(2)]
		private readonly IDataObserverListener _listener;

		private int _changeTick;

		public int ChangeTick
		{
			get
			{
				return 0;
			}
		}

		protected DataObserver(IReplicationClock clock, [System.Runtime.CompilerServices.Nullable(2)] IDataObserverListener listener)
		{
		}

		public void Activate()
		{
		}

		public void Deactivate()
		{
		}

		protected abstract void Attach();

		protected abstract void Detach();

		public abstract void Visit<TIn>(IInDataObserverVisitor<TIn> visitor, TIn arg);

		public abstract TOut Visit<TOut>(IOutDataObserverVisitor<TOut> visitor);

		public abstract TOut Visit<TIn, TOut>(IInOutDataObserverVisitor<TIn, TOut> visitor, TIn arg);

		protected void MarkChanged()
		{
		}
	}
}
