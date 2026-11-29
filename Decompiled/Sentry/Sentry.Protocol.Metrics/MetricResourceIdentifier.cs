using System.Runtime.CompilerServices;
using System.Text;

namespace Sentry.Protocol.Metrics;

internal record struct MetricResourceIdentifier(MetricType MetricType, string Key, MeasurementUnit Unit)
{
	public MetricType MetricType { get; set; } = MetricType.Counter;

	public string Key { get; set; } = null;

	public MeasurementUnit Unit { get; set; } = default;

	public override string ToString()
	{
		return null;
	}

	[CompilerGenerated]
	private readonly bool PrintMembers(StringBuilder builder)
	{
		return false;
	}

	[CompilerGenerated]
	public readonly bool Equals(MetricResourceIdentifier other)
	{
		return false;
	}

	[CompilerGenerated]
	public readonly void Deconstruct(out MetricType MetricType, out string Key, out MeasurementUnit Unit)
	{
		MetricType = default;
		Key = null;
		Unit = default;
	}
}
