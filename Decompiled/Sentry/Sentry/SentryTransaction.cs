using System;
using System.Collections.Generic;
using System.Text.Json;
using Sentry.Extensibility;
using Sentry.Internal;
using Sentry.Protocol;
using Sentry.Protocol.Metrics;

namespace Sentry;

public class SentryTransaction : ITransactionData, ISpanData, ITraceContext, IHasData, IHasTags, IHasExtra, ITransactionContext, IEventLike, ISentryJsonSerializable
{
	private Dictionary<string, Measurement>? _measurements;

	private SentryRequest? _request;

	private readonly SentryContexts _contexts;

	private SentryUser? _user;

	private IReadOnlyList<string>? _fingerprint;

	private List<Breadcrumb> _breadcrumbs;

	private Dictionary<string, string> _tags;

	private SentrySpan[] _spans;

	private readonly MetricsSummary? _metricsSummary;

	public SentryId EventId { get; private set; }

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

	public string? Origin
	{
		get
		{
			return null;
		}
		private set
		{
		}
	}

	public SpanId? ParentSpanId
	{
		get
		{
			return null;
		}
		private set
		{
		}
	}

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

	public string Name { get; private set; }

	public TransactionNameSource NameSource { get; }

	public bool? IsParentSampled { get; set; }

	public string? Platform { get; set; }

	public string? Release { get; set; }

	public string? Distribution { get; set; }

	public DateTimeOffset StartTimestamp { get; private set; }

	public DateTimeOffset? EndTimestamp { get; internal set; }

	public IReadOnlyDictionary<string, Measurement> Measurements => null;

	public string Operation
	{
		get
		{
			return null;
		}
		private set
		{
		}
	}

	public string? Description
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public SpanStatus? Status
	{
		get
		{
			return null;
		}
		private set
		{
		}
	}

	public bool? IsSampled
	{
		get
		{
			return null;
		}
		internal set
		{
		}
	}

	public double? SampleRate { get; internal set; }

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

	public IReadOnlyDictionary<string, string> Tags => null;

	public IReadOnlyCollection<SentrySpan> Spans => null;

	public bool IsFinished => false;

	internal DynamicSamplingContext? DynamicSamplingContext { get; set; }

	internal ITransactionProfiler? TransactionProfiler { get; set; }

	public IReadOnlyDictionary<string, object?> Data => null;

	[Obsolete("Use Data")]
	public IReadOnlyDictionary<string, object?> Extra => null;

	public void SetMeasurement(string name, Measurement measurement)
	{
	}

	private SentryTransaction(string name, TransactionNameSource nameSource)
	{
	}

	public SentryTransaction(string name, string operation)
	{
	}

	public SentryTransaction(string name, string operation, TransactionNameSource nameSource)
	{
	}

	public SentryTransaction(ITransactionTracer tracer)
	{
	}

	internal static SentrySpan[] FromTracerSpans(ITransactionTracer tracer)
	{
		return null;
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

	public SentryTraceHeader GetTraceHeader()
	{
		return null;
	}

	internal void Redact()
	{
	}

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}

	public static SentryTransaction FromJson(JsonElement json)
	{
		return null;
	}
}
