using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Sentry.Protocol.Metrics;

namespace Sentry;

internal class MetricsSummaryAggregator
{
	private Lazy<ConcurrentDictionary<string, SpanMetric>> LazyMeasurements { get; }

	internal ConcurrentDictionary<string, SpanMetric> Measurements => null;

	public void Add(MetricType ty, string key, double value = 1.0, MeasurementUnit? unit = null, IDictionary<string, string>? tags = null)
	{
	}
}
