using System;
using System.Collections.Generic;
using Sentry.Infrastructure;

namespace Sentry.Internal;

internal sealed class DefaultSentryMetricEmitter : SentryMetricEmitter, IDisposable
{
	private readonly IHub _hub;

	private readonly SentryOptions _options;

	private readonly ISystemClock _clock;

	private readonly BatchProcessor<SentryMetric> _batchProcessor;

	internal DefaultSentryMetricEmitter(IHub hub, SentryOptions options, ISystemClock clock, int batchCount, TimeSpan batchInterval)
	{
	}

	private protected override void CaptureMetric<T>(SentryMetricType type, string name, T value, string? unit, IEnumerable<KeyValuePair<string, object>>? attributes, Scope? scope)
	{
	}

	private protected override void CaptureMetric<T>(SentryMetricType type, string name, T value, string? unit, ReadOnlySpan<KeyValuePair<string, object>> attributes, Scope? scope)
	{
	}

	private protected override void CaptureMetric<T>(SentryMetric<T> metric)
	{
	}

	protected internal override void Flush()
	{
	}

	public void Dispose()
	{
	}
}
