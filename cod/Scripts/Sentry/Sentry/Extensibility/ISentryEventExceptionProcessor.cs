using System;
using System.Runtime.CompilerServices;

namespace Sentry.Extensibility
{
	[NullableContext(1)]
	public interface ISentryEventExceptionProcessor
	{
		void Process(Exception exception, SentryEvent sentryEvent);
	}
}
