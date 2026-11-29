using System;
using System.Collections.Generic;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry.Protocol.Metrics;

internal class SetMetric : Metric
{
	private readonly HashSet<int> _value;

	public IReadOnlyCollection<int> Value => null;

	public SetMetric()
	{
	}

	public SetMetric(string key, int value, MeasurementUnit? unit = null, IDictionary<string, string>? tags = null, DateTimeOffset? timestamp = null)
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
