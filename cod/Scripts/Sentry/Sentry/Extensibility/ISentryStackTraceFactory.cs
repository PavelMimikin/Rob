using System;
using System.Runtime.CompilerServices;

namespace Sentry.Extensibility
{
	[NullableContext(2)]
	public interface ISentryStackTraceFactory
	{
		SentryStackTrace Create(Exception exception = null);
	}
}
