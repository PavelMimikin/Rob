using Sentry.Extensibility;

namespace Sentry;

internal static class SentryLogLevelExtensions
{
	internal static (string?, int?) ToSeverityTextAndOptionalSeverityNumber(this SentryLogLevel level, IDiagnosticLogger? logger)
	{
		return default;
	}

	internal static SentryLogLevel FromValue(int value, IDiagnosticLogger? logger)
	{
		return (SentryLogLevel)0;
	}
}
