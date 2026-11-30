using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Sentry.Internal;
using Sentry.Protocol;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	public sealed class TransactionTracer : IBaseTracer, ITransactionTracer, ITransactionData, ISpanData, ITraceContext, IHasData, IHasTags, IHasExtra, ITransactionContext, IEventLike, ISpan, IDisposable
	{
		[Nullable(0)]
		private class LastActiveSpanTracker
		{
			private readonly object _lock;

			private readonly Lazy<Stack<ISpan>> _trackedSpans;

			private Stack<ISpan> TrackedSpans
			{
				get
				{
					return null;
				}
			}

			public void Push(ISpan span)
			{
			}

			[NullableContext(2)]
			public ISpan PeekActive()
			{
				return null;
			}

			public void Clear()
			{
			}
		}

		private readonly IHub _hub;

		[Nullable(2)]
		private readonly SentryOptions _options;

		[Nullable(2)]
		private readonly Timer _idleTimer;

		private readonly SentryStopwatch _stopwatch;

		private InterlockedBoolean _hasFinished;

		private InterlockedBoolean _cancelIdleTimeout;

		private readonly Instrumenter _instrumenter;

		[CompilerGenerated]
		private readonly SpanId? _003CParentSpanId_003Ek__BackingField;

		[Nullable(2)]
		private SentryRequest _request;

		private readonly SentryContexts _contexts;

		[Nullable(2)]
		private SentryUser _user;

		[Nullable(new byte[] { 2, 1 })]
		private IReadOnlyList<string> _fingerprint;

		private readonly ConcurrentBagLite<Breadcrumb> _breadcrumbs;

		private readonly ConcurrentDictionary<string, string> _tags;

		private readonly ConcurrentBagLite<ISpan> _spans;

		private readonly ConcurrentDictionary<string, Measurement> _measurements;

		private readonly Lazy<MetricsSummaryAggregator> _metricsSummary;

		private readonly LastActiveSpanTracker _activeSpanTracker;

		bool IBaseTracer.IsOtelInstrumenter
		{
			get
			{
				return false;
			}
		}

		public SpanId SpanId
		{
			get
			{
				return default(SpanId);
			}
			private set
			{
			}
		}

		public SpanId? ParentSpanId
		{
			[CompilerGenerated]
			get
			{
				return _003CParentSpanId_003Ek__BackingField;
			}
		}

		public SentryId TraceId
		{
			get
			{
				return default(SentryId);
			}
			private set
			{
			}
		}

		public string Name { get; set; }

		public TransactionNameSource NameSource { get; set; }

		public bool? IsParentSampled { get; set; }

		[Nullable(2)]
		[field: Nullable(2)]
		public string Platform
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		[Nullable(2)]
		[field: Nullable(2)]
		public string Release
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		[Nullable(2)]
		[field: Nullable(2)]
		public string Distribution
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		public DateTimeOffset StartTimestamp { get; internal set; }

		public DateTimeOffset? EndTimestamp { get; internal set; }

		public string Operation
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[Nullable(2)]
		[field: Nullable(2)]
		public string Description
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		public SpanStatus? Status
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool? IsSampled
		{
			get
			{
				return null;
			}
		}

		public double? SampleRate { get; internal set; }

		internal double? SampleRand { get; set; }

		public SentryLevel? Level { get; set; }

		public SentryRequest Request
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public SentryContexts Contexts
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public SentryUser User
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[Nullable(2)]
		[field: Nullable(2)]
		public string Environment
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		[Nullable(2)]
		string IEventLike.TransactionName
		{
			[NullableContext(2)]
			get
			{
				return null;
			}
			[NullableContext(2)]
			set
			{
			}
		}

		public SdkVersion Sdk { get; internal set; }

		public IReadOnlyList<string> Fingerprint
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public IReadOnlyCollection<Breadcrumb> Breadcrumbs
		{
			get
			{
				return null;
			}
		}

		[Nullable(new byte[] { 1, 1, 2 })]
		[Obsolete("Use Data")]
		public IReadOnlyDictionary<string, object> Extra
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

		public IReadOnlyDictionary<string, string> Tags
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyCollection<ISpan> Spans
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyDictionary<string, Measurement> Measurements
		{
			get
			{
				return null;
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

		public bool IsFinished
		{
			get
			{
				return false;
			}
		}

		[Nullable(2)]
		[field: Nullable(2)]
		internal DynamicSamplingContext DynamicSamplingContext
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		[Nullable(2)]
		[field: Nullable(2)]
		internal ITransactionProfiler TransactionProfiler
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		internal bool IsSentryRequest { get; set; }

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

		public TransactionTracer(IHub hub, ITransactionContext context)
		{
		}

		internal TransactionTracer(IHub hub, string name, string operation, TransactionNameSource nameSource = TransactionNameSource.Custom)
		{
		}

		internal TransactionTracer(IHub hub, ITransactionContext context, TimeSpan? idleTimeout = null)
		{
		}

		public void AddBreadcrumb(Breadcrumb breadcrumb)
		{
		}

		[Obsolete("Use SetData")]
		public void SetExtra(string key, [Nullable(2)] object value)
		{
		}

		public void SetData(string key, [Nullable(2)] object value)
		{
		}

		public void SetTag(string key, string value)
		{
		}

		public void UnsetTag(string key)
		{
		}

		public void SetMeasurement(string name, Measurement measurement)
		{
		}

		public ISpan StartChild(string operation)
		{
			return null;
		}

		internal ISpan StartChild(SpanId? spanId, SpanId parentSpanId, string operation, Instrumenter instrumenter = Instrumenter.Sentry)
		{
			return null;
		}

		private void AddChildSpan(SpanTracer span)
		{
		}

		[NullableContext(2)]
		public ISpan GetLastActiveSpan()
		{
			return null;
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

		private void ReleaseSpans()
		{
		}

		public void Dispose()
		{
		}
	}
}
