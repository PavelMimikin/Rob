using System.Collections.Generic;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry.Protocol.Metrics;

internal class MetricsSummary : ISentryJsonSerializable
{
	private readonly IDictionary<string, List<SpanMetric>> _measurements;

	public MetricsSummary(MetricsSummaryAggregator aggregator)
	{
	}

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}
}
