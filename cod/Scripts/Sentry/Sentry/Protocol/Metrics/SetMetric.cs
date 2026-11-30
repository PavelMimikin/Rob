using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry.Protocol.Metrics
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class SetMetric : Metric
	{
		private readonly HashSet<int> _value;

		public IReadOnlyCollection<int> Value
		{
			get
			{
				return null;
			}
		}

		public SetMetric()
		{
		}

		public SetMetric(string key, int value, MeasurementUnit? unit = null, [Nullable(new byte[] { 2, 1, 1 })] IDictionary<string, string> tags = null, DateTimeOffset? timestamp = null)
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
