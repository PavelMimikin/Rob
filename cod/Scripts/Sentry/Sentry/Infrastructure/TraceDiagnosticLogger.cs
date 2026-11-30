using System.Runtime.CompilerServices;

namespace Sentry.Infrastructure
{
	public class TraceDiagnosticLogger : DiagnosticLogger
	{
		public TraceDiagnosticLogger(SentryLevel minimalLevel)
			: base(SentryLevel.Debug)
		{
		}

		[NullableContext(1)]
		protected override void LogMessage(string message)
		{
		}
	}
}
