using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Sentry.Internal;
using Sentry.Protocol;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	public sealed class SpanTracer : IBaseTracer, ISpan, ISpanData, ITraceContext, IHasData, IHasTags, IHasExtra, IDisposable
	{
		private readonly IHub _hub;

		private readonly SentryStopwatch _stopwatch;

		[Nullable(2)]
		private string _origin;

		private readonly Instrumenter _instrumenter;

		[CompilerGenerated]
		private readonly TransactionTracer _003CTransaction_003Ek__BackingField;

		private readonly Lazy<MetricsSummaryAggregator> _metricsSummary;

		[CompilerGenerated]
		private readonly SentryId _003CTraceId_003Ek__BackingField;

		[Nullable(new byte[] { 1, 1, 2 })]
		private readonly ConcurrentDictionary<string, object> _data;

		bool IBaseTracer.IsOtelInstrumenter
		{
			get
			{
				return false;
			}
		}

		internal TransactionTracer Transaction
		{
			[CompilerGenerated]
			get
			{
				return _003CTransaction_003Ek__BackingField;
			}
		}

		internal MetricsSummaryAggregator MetricsSummary
		{
			get
			{
				return null;
			}
		}

		internal bool HasMetrics
		{
			get
			{
				return false;
			}
		}

		public SpanId SpanId { get; internal set; }

		public SpanId? ParentSpanId { get; internal set; }

		public SentryId TraceId
		{
			[CompilerGenerated]
			get
			{
				return _003CTraceId_003Ek__BackingField;
			}
		}

		public DateTimeOffset StartTimestamp { get; internal set; }

		public DateTimeOffset? EndTimestamp { get; internal set; }

		public bool IsFinished
		{
			get
			{
				return false;
			}
		}

		[Nullable(new byte[] { 2, 1, 1 })]
		[field: Nullable(new byte[] { 2, 1, 1 })]
		internal Dictionary<string, Measurement> InternalMeasurements
		{
			get; [param: Nullable(new byte[] { 2, 1, 1 })]
			private set;
		}

		public IReadOnlyDictionary<string, Measurement> Measurements
		{
			get
			{
				return null;
			}
		}

		public string Operation { get; set; }

		[Nullable(2)]
		[field: Nullable(2)]
		public string Description
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		public SpanStatus? Status { get; set; }

		internal bool IsSentryRequest { get; set; }

		public bool? IsSampled { get; internal set; }

		[Nullable(new byte[] { 2, 1, 1 })]
		[field: Nullable(new byte[] { 2, 1, 1 })]
		internal ConcurrentDictionary<string, string> InternalTags
		{
			get; [param: Nullable(new byte[] { 2, 1, 1 })]
			private set;
		}

		public IReadOnlyDictionary<string, string> Tags
		{
			get
			{
				return null;
			}
		}

		[Nullable(new byte[] { 1, 1, 2 })]
		public IReadOnlyDictionary<string, object> Data
		{
			get
			{
				return null;
			}
		}

		[Nullable(new byte[] { 1, 1, 2 })]
		public IReadOnlyDictionary<string, object> Extra
		{
			get
			{
				return null;
			}
		}

		[Nullable(2)]
		[field: Nullable(2)]
		internal Func<bool> IsFiltered
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		[Nullable(2)]
		public string Origin
		{
			[NullableContext(2)]
			get
			{
				return null;
			}
			[NullableContext(2)]
			internal set
			{
			}
		}

		public void SetMeasurement(string name, Measurement measurement)
		{
		}

		public void SetTag(string key, string value)
		{
		}

		public void UnsetTag(string key)
		{
		}

		public void SetData(string key, [Nullable(2)] object value)
		{
		}

		public void SetExtra(string key, [Nullable(2)] object value)
		{
		}

		public SpanTracer(IHub hub, TransactionTracer transaction, SpanId? parentSpanId, SentryId traceId, string operation)
		{
		}

		internal SpanTracer(IHub hub, TransactionTracer transaction, SpanId spanId, SpanId? parentSpanId, SentryId traceId, string operation, Instrumenter instrumenter = Instrumenter.Sentry)
		{
		}

		public ISpan StartChild(string operation)
		{
			return null;
		}

		internal void Unfinish()
		{
		}

		public void Finish()
		{
		}

		public void Finish(SpanStatus status)
		{
		}

		public void Finish(Exception exception, SpanStatus status)
		{
		}

		public void Finish(Exception exception)
		{
		}

		public SentryTraceHeader GetTraceHeader()
		{
			return null;
		}

		public void Dispose()
		{
		}
	}
}
