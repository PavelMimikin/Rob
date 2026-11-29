using System;

namespace Sentry.Internal;

internal sealed class DisabledSentryStructuredLogger : SentryStructuredLogger
{
	internal static DisabledSentryStructuredLogger Instance { get; }

	internal DisabledSentryStructuredLogger()
	{
	}

	private protected override void CaptureLog(SentryLogLevel level, string template, object[]? parameters, Action<SentryLog>? configureLog)
	{
	}

	protected internal override void CaptureLog(SentryLog log)
	{
	}

	protected internal override void Flush()
	{
	}
}
