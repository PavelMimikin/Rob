using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Sentry.Protocol.Metrics;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class MetricsSummaryAggregator
	{
		[CompilerGenerated]
		private readonly Lazy<ConcurrentDictionary<string, SpanMetric>> _003CLazyMeasurements_003Ek__BackingField;

		private Lazy<ConcurrentDictionary<string, SpanMetric>> LazyMeasurements
		{
			[CompilerGenerated]
			get
			{
				return _003CLazyMeasurements_003Ek__BackingField;
			}
		}

		internal ConcurrentDictionary<string, SpanMetric> Measurements
		{
			get
			{
				return null;
			}
		}

		public void Add(MetricType ty, string key, double value = 1.0, MeasurementUnit? unit = null, [Nullable(new byte[] { 2, 1, 1 })] IDictionary<string, string> tags = null)
		{
		}
	}
}
