using System.Runtime.CompilerServices;

namespace Sentry.Infrastructure
{
	public class ConsoleDiagnosticLogger : DiagnosticLogger
	{
		public ConsoleDiagnosticLogger(SentryLevel minimalLevel)
			: base(SentryLevel.Debug)
		{
		}

		[NullableContext(1)]
		protected override void LogMessage(string message)
		{
		}
	}
}
