using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using Sentry.Internal;
using Sentry.Protocol;

namespace Sentry;

public sealed class TransactionTracer : IBaseTracer, ITransactionTracer, ITransactionData, ISpanData, ITraceContext, IHasData, IHasTags, IHasExtra, ITransactionContext, IEventLike, ISpan, IDisposable
{
	private class LastActiveSpanTracker
	{
		private readonly object _lock;

		private readonly Lazy<Stack<ISpan>> _trackedSpans;

		private Stack<ISpan> TrackedSpans => null;

		public void Push(ISpan span)
		{
		}

		public ISpan? PeekActive()
		{
			return null;
		}

		public void Clear()
		{
		}
	}

	private readonly IHub _hub;

	private readonly SentryOptions? _options;

	private readonly Timer? _idleTimer;

	private readonly SentryStopwatch _stopwatch;

	private InterlockedBoolean _hasFinished;

	private InterlockedBoolean _cancelIdleTimeout;

	private readonly Instrumenter _instrumenter;

	private SentryRequest? _request;

	private readonly SentryContexts _contexts;

	private SentryUser? _user;

	private IReadOnlyList<string>? _fingerprint;

	private readonly ConcurrentBagLite<Breadcrumb> _breadcrumbs;

	private readonly ConcurrentDictionary<string, string> _tags;

	private readonly ConcurrentBagLite<ISpan> _spans;

	private readonly ConcurrentDictionary<string, Measurement> _measurements;

	private readonly Lazy<MetricsSummaryAggregator> _metricsSummary;

	private readonly LastActiveSpanTracker _activeSpanTracker;

	bool IBaseTracer.IsOtelInstrumenter => false;

	public SpanId SpanId
	{
		get
		{
			return default;
		}
		private set
		{
		}
	}

	public SpanId? ParentSpanId { get; }

	public SentryId TraceId
	{
		get
		{
			return default;
		}
		private set
		{
		}
	}

	public string Name { get; set; }

	public TransactionNameSource NameSource { get; set; }

	public bool? IsParentSampled { get; set; }

	public string? Platform { get; set; }

	public string? Release { get; set; }

	public string? Distribution { get; set; }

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

	public string? Description { get; set; }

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

	public bool? IsSampled => null;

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

	public string? Environment { get; set; }

	string? IEventLike.TransactionName
	{
		get
		{
			return null;
		}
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

	public IReadOnlyCollection<Breadcrumb> Breadcrumbs => null;

	[Obsolete("Use Data")]
	public IReadOnlyDictionary<string, object?> Extra => null;

	public IReadOnlyDictionary<string, object?> Data => null;

	public IReadOnlyDictionary<string, string> Tags => null;

	public IReadOnlyCollection<ISpan> Spans => null;

	public IReadOnlyDictionary<string, Measurement> Measurements => null;

	internal MetricsSummaryAggregator MetricsSummary => null;

	internal bool HasMetrics => false;

	public bool IsFinished => false;

	internal DynamicSamplingContext? DynamicSamplingContext { get; set; }

	internal ITransactionProfiler? TransactionProfiler { get; set; }

	internal bool IsSentryRequest { get; set; }

	public string? Origin
	{
		get
		{
			return null;
		}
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
	public void SetExtra(string key, object? value)
	{
	}

	public void SetData(string key, object? value)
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

	public ISpan? GetLastActiveSpan()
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
