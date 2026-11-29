using System;
using System.Collections.Concurrent;

namespace Framework.Core.SynchronizationContext;

public class SynchronizationContext : ISynchronizationContext, IActionQueue
{
	private readonly ConcurrentQueue<Action> _queue;

	public void Synchronize()
	{
	}

	public void Enqueue(Action action)
	{
	}
}
