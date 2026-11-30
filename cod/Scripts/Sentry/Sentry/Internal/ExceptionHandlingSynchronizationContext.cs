using System;
using System.Runtime.CompilerServices;
using System.Threading;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class ExceptionHandlingSynchronizationContext : SynchronizationContext
	{
		public ExceptionHandlingSynchronizationContext(Action<Exception> exceptionHandler, [Nullable(2)] SynchronizationContext innerContext)
		{
		}

		public override void Post(SendOrPostCallback d, [Nullable(2)] object state)
		{
		}
	}
}
