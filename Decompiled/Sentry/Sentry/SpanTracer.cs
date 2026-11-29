using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Sentry.Internal;
using Sentry.Protocol;

namespace Sentry;

public sealed class SpanTracer : IBaseTracer, ISpan, ISpanData, ITraceContext, IHasData, IHasTags, IHasExtra, IDisposable
{
	private readonly IHub _hub;

	private readonly SentryStopwatch _stopwatch;

	private string? _origin;

	private readonly Instrumenter _instrumenter;

	private readonly Lazy<MetricsSummaryAggregator> _metricsSummary;

	private readonly ConcurrentDictionary<string, object?> _data;

	bool IBaseTracer.IsOtelInstrumenter => false;

	internal TransactionTracer Transaction { get; }

	internal MetricsSummaryAggregator MetricsSummary => null;

	internal bool HasMetrics => false;

	public SpanId SpanId { get; internal set; }

	public SpanId? ParentSpanId { get; internal set; }

	public SentryId TraceId { get; }

	public DateTimeOffset StartTimestamp { get; internal set; }

	public DateTimeOffset? EndTimestamp { get; internal set; }

	public bool IsFinished => false;

	internal Dictionary<string, Measurement>? InternalMeasurements { get; private set; }

	public IReadOnlyDictionary<string, Measurement> Measurements => null;

	public string Operation { get; set; }

	public string? Description { get; set; }

	public SpanStatus? Status { get; set; }

	internal bool IsSentryRequest { get; set; }

	public bool? IsSampled { get; internal set; }

	internal ConcurrentDictionary<string, string>? InternalTags { get; private set; }

	public IReadOnlyDictionary<string, string> Tags => null;

	public IReadOnlyDictionary<string, object?> Data => null;

	public IReadOnlyDictionary<string, object?> Extra => null;

	internal Func<bool>? IsFiltered { get; set; }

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

	public void SetMeasurement(string name, Measurement measurement)
	{
	}

	public void SetTag(string key, string value)
	{
	}

	public void UnsetTag(string key)
	{
	}

	public void SetData(string key, object? value)
	{
	}

	public void SetExtra(string key, object? value)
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
