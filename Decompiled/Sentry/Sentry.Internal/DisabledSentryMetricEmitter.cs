using System;
using System.Collections.Generic;

namespace Sentry.Internal;

internal sealed class DisabledSentryMetricEmitter : SentryMetricEmitter
{
	internal static DisabledSentryMetricEmitter Instance { get; }

	internal DisabledSentryMetricEmitter()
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
}
