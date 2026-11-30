using System;
using System.Runtime.CompilerServices;
using Framework.Replication.DataObserver;

namespace Framework.Replication.Provider.DataObserver
{
	public interface ICompositeDataObserverProvider
	{
		[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1 })]
		ReadOnlySpan<IDataObserverNode> Items { get; }
	}
}
