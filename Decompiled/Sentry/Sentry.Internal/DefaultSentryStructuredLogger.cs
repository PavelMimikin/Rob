using System;
using Sentry.Infrastructure;

namespace Sentry.Internal;

internal sealed class DefaultSentryStructuredLogger : SentryStructuredLogger, IDisposable
{
	private readonly IHub _hub;

	private readonly SentryOptions _options;

	private readonly ISystemClock _clock;

	private readonly BatchProcessor<SentryLog> _batchProcessor;

	internal DefaultSentryStructuredLogger(IHub hub, SentryOptions options, ISystemClock clock, int batchCount, TimeSpan batchInterval)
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

	public void Dispose()
	{
	}
}
