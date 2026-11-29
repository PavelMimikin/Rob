using System;
using System.Threading;

namespace Sentry.Internal;

internal class ExceptionHandlingSynchronizationContext : SynchronizationContext
{
	public ExceptionHandlingSynchronizationContext(Action<Exception> exceptionHandler, SynchronizationContext? innerContext)
	{
	}

	public override void Post(SendOrPostCallback d, object? state)
	{
	}
}
