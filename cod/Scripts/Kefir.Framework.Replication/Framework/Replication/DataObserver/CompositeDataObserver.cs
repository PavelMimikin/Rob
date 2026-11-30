using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Clock;
using Framework.Replication.Data;
using Framework.Replication.DataObserverBuilder;
using Framework.Replication.Provider.Data;
using Framework.Replication.Provider.DataObserver;
using Framework.Replication.Visitor.DataObserver;

namespace Framework.Replication.DataObserver
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class CompositeDataObserver<T> : DataObserver, ICompositeDataObserverProvider, IDataObserverListener where T : IData
	{
		private readonly IDataObserver[] _observers;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1 })]
		ReadOnlySpan<IDataObserverNode> ICompositeDataObserverProvider.Items
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(ReadOnlySpan<IDataObserverNode>);
			}
		}

		public CompositeDataObserver(ICompositeDataProvider<T> dataProvider, IDataObserverBuilder observerBuilder, IReplicationClock clock, [System.Runtime.CompilerServices.Nullable(2)] IDataObserverListener listener)
			: base(null, null)
		{
		}

		void IDataObserverListener.Notify(IDataObserver observer)
		{
		}

		protected override void Attach()
		{
		}

		protected override void Detach()
		{
		}

		public override void Visit<TIn>(IInDataObserverVisitor<TIn> visitor, TIn arg)
		{
		}

		public override TOut Visit<TOut>(IOutDataObserverVisitor<TOut> visitor)
		{
			return default(TOut);
		}

		public override TOut Visit<TIn, TOut>(IInOutDataObserverVisitor<TIn, TOut> visitor, TIn arg)
		{
			return default(TOut);
		}
	}
}
