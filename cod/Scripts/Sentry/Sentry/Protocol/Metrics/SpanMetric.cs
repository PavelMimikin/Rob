using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry.Protocol.Metrics
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class SpanMetric : IEquatable<SpanMetric>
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

		[Nullable(new byte[] { 2, 1, 1 })]
		[field: Nullable(new byte[] { 2, 1, 1 })]
		public IDictionary<string, string> Tags
		{
			get; [param: Nullable(new byte[] { 2, 1, 1 })]
			set;
		}

		public double Min { get; private set; }

		public double Max { get; private set; }

		public double Sum { get; private set; }

		public double Count { get; private set; }

		public string ExportKey
		{
			get
			{
				return null;
			}
		}

		public SpanMetric(MetricType MetricType, string key, double value, MeasurementUnit unit, [Nullable(new byte[] { 2, 1, 1 })] IDictionary<string, string> tags = null)
		{
		}

		public void Add(double value)
		{
		}

		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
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

		[NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(SpanMetric left, SpanMetric right)
		{
			return false;
		}

		[NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(SpanMetric left, SpanMetric right)
		{
			return false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return 0;
		}

		[NullableContext(2)]
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return false;
		}

		[NullableContext(2)]
		[CompilerGenerated]
		public virtual bool Equals(SpanMetric other)
		{
			return false;
		}

		[CompilerGenerated]
		protected SpanMetric(SpanMetric original)
		{
		}
	}
}
