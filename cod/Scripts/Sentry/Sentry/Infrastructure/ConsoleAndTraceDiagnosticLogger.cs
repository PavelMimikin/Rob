using System.Runtime.CompilerServices;

namespace Sentry.Infrastructure
{
	public class ConsoleAndTraceDiagnosticLogger : DiagnosticLogger
	{
		public ConsoleAndTraceDiagnosticLogger(SentryLevel minimalLevel)
			: base(SentryLevel.Debug)
		{
		}

		[NullableContext(1)]
		protected override void LogMessage(string message)
		{
		}
	}
}
