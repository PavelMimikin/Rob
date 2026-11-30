using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry.Protocol.Metrics
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class MetricsSummary : ISentryJsonSerializable
	{
		private readonly IDictionary<string, List<SpanMetric>> _measurements;

		public MetricsSummary(MetricsSummaryAggregator aggregator)
		{
		}

		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}
	}
}
