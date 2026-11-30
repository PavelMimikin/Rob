using System;
using System.Runtime.CompilerServices;

namespace Framework.Core.SynchronizationContext
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface IActionQueue
	{
		void Enqueue(Action action);
	}
}
