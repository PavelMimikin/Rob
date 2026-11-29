namespace Sentry.Infrastructure;

public class ConsoleAndTraceDiagnosticLogger : DiagnosticLogger
{
	public ConsoleAndTraceDiagnosticLogger(SentryLevel minimalLevel)
		: base(SentryLevel.Debug)
	{
	}

	protected override void LogMessage(string message)
	{
	}
}
