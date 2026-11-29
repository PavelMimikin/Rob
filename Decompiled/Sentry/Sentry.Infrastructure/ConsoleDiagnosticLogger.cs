namespace Sentry.Infrastructure;

public class ConsoleDiagnosticLogger : DiagnosticLogger
{
	public ConsoleDiagnosticLogger(SentryLevel minimalLevel)
		: base(SentryLevel.Debug)
	{
	}

	protected override void LogMessage(string message)
	{
	}
}
