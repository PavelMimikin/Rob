using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry.Protocol.Metrics
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class DistributionMetric : Metric
	{
		private readonly List<double> _value;

		public IReadOnlyList<double> Value
		{
			get
			{
				return null;
			}
		}

		public DistributionMetric()
		{
		}

		public DistributionMetric(string key, double value, MeasurementUnit? unit = null, [Nullable(new byte[] { 2, 1, 1 })] IDictionary<string, string> tags = null, DateTimeOffset? timestamp = null)
		{
		}

		public override void Add(double value)
		{
		}

		protected override void WriteValues(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		protected override IEnumerable<IConvertible> SerializedStatsdValues()
		{
			return null;
		}
	}
}
