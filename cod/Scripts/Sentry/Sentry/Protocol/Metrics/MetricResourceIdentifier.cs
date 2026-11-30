using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Sentry.Protocol.Metrics
{
	[NullableContext(1)]
	[Nullable(0)]
	internal struct MetricResourceIdentifier : IEquatable<MetricResourceIdentifier>
	{
		public MetricType MetricType
		{
			[IsReadOnly]
			get;
			set; }

		public string Key
		{
			[IsReadOnly]
			get;
			set; }

		public MeasurementUnit Unit
		{
			[IsReadOnly]
			get;
			set; }

		public MetricResourceIdentifier(MetricType MetricType, string Key, MeasurementUnit Unit)
		{
			this.MetricType = MetricType.Counter;
			this.Key = null;
			this.Unit = default(MeasurementUnit);
		}

		public override string ToString()
		{
			return null;
		}

		[IsReadOnly]
		[NullableContext(0)]
		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public static bool operator !=(MetricResourceIdentifier left, MetricResourceIdentifier right)
		{
			return false;
		}

		[CompilerGenerated]
		public static bool operator ==(MetricResourceIdentifier left, MetricResourceIdentifier right)
		{
			return false;
		}

		[IsReadOnly]
		[CompilerGenerated]
		public override int GetHashCode()
		{
			return 0;
		}

		[IsReadOnly]
		[NullableContext(0)]
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return false;
		}

		[IsReadOnly]
		[CompilerGenerated]
		public bool Equals(MetricResourceIdentifier other)
		{
			return false;
		}

		[IsReadOnly]
		[CompilerGenerated]
		public void Deconstruct(out MetricType MetricType, out string Key, out MeasurementUnit Unit)
		{
			MetricType = default(MetricType);
			Key = null;
			Unit = default(MeasurementUnit);
		}
	}
}
