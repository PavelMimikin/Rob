using System.IO;

namespace Sentry.Infrastructure;

public class FileDiagnosticLogger : DiagnosticLogger
{
	private readonly bool _alsoWriteToConsole;

	private readonly StreamWriter _writer;

	public FileDiagnosticLogger(string path, bool alsoWriteToConsole = false)
		: base(SentryLevel.Debug)
	{
	}

	public FileDiagnosticLogger(string path, SentryLevel minimalLevel, bool alsoWriteToConsole = false)
		: base(SentryLevel.Debug)
	{
	}

	protected override void LogMessage(string message)
	{
	}
}
