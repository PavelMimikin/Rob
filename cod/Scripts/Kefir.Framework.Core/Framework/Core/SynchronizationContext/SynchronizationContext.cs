using System;
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;

namespace Framework.Core.SynchronizationContext
{
	public class SynchronizationContext : ISynchronizationContext, IActionQueue
	{
		[System.Runtime.CompilerServices.Nullable(1)]
		private readonly ConcurrentQueue<Action> _queue;

		public void Synchronize()
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		public void Enqueue(Action action)
		{
		}
	}
}
