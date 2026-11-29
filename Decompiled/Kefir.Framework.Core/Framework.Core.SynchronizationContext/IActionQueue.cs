using System;

namespace Framework.Core.SynchronizationContext;

public interface IActionQueue
{
	void Enqueue(Action action);
}
