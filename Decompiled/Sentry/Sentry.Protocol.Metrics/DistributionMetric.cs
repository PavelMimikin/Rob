using System;
using System.Collections.Generic;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry.Protocol.Metrics;

internal class DistributionMetric : Metric
{
	private readonly List<double> _value;

	public IReadOnlyList<double> Value => null;

	public DistributionMetric()
	{
	}

	public DistributionMetric(string key, double value, MeasurementUnit? unit = null, IDictionary<string, string>? tags = null, DateTimeOffset? timestamp = null)
	{
	}

	public override void Add(double value)
	{
	}

	protected override void WriteValues(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}

	protected override IEnumerable<IConvertible> SerializedStatsdValues()
	{
		return null;
	}
}
