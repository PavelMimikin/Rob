namespace Sentry.Infrastructure;

public class TraceDiagnosticLogger : DiagnosticLogger
{
	public TraceDiagnosticLogger(SentryLevel minimalLevel)
		: base(SentryLevel.Debug)
	{
	}

	protected override void LogMessage(string message)
	{
	}
}
