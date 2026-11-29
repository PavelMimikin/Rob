using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry.Protocol.Metrics;

internal record SpanMetric
{
	[CompilerGenerated]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return null;
		}
	}

	public MetricType MetricType { get; set; }

	public string Key { get; set; }

	public MeasurementUnit Unit { get; set; }

	public IDictionary<string, string>? Tags { get; set; }

	public double Min { get; private set; }

	public double Max { get; private set; }

	public double Sum { get; private set; }

	public double Count { get; private set; }

	public string ExportKey => null;

	public SpanMetric(MetricType MetricType, string key, double value, MeasurementUnit unit, IDictionary<string, string>? tags = null)
	{
	}

	public void Add(double value)
	{
	}

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}

	[CompilerGenerated]
	public override string ToString()
	{
		return null;
	}

	[CompilerGenerated]
	protected virtual bool PrintMembers(StringBuilder builder)
	{
		return false;
	}

	[CompilerGenerated]
	public virtual bool Equals(SpanMetric? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected SpanMetric(SpanMetric original)
	{
	}
}
