using System;
using System.Runtime.CompilerServices;

namespace Sentry.Extensibility
{
	public abstract class SentryEventExceptionProcessor<TException> : ISentryEventExceptionProcessor where TException : Exception
	{
		[NullableContext(1)]
		public void Process([Nullable(2)] Exception exception, SentryEvent sentryEvent)
		{
		}

		[NullableContext(1)]
		protected internal abstract void ProcessException(TException exception, SentryEvent sentryEvent);
	}
}
