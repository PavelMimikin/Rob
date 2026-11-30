using System;
using System.Runtime.CompilerServices;

namespace Sentry.Extensibility
{
	[NullableContext(1)]
	public interface IDiagnosticLogger
	{
		bool IsEnabled(SentryLevel level);

		void Log(SentryLevel logLevel, string message, [Nullable(2)] Exception exception = null, [Nullable(new byte[] { 1, 2 })] params object[] args);
	}
}
