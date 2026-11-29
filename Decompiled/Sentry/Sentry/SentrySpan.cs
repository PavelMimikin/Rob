using System;
using System.Collections.Generic;
using System.Text.Json;
using Sentry.Extensibility;
using Sentry.Protocol;
using Sentry.Protocol.Metrics;

namespace Sentry;

public class SentrySpan : ISpanData, ITraceContext, IHasData, IHasTags, IHasExtra, ISentryJsonSerializable
{
	private Dictionary<string, Measurement>? _measurements;

	private Dictionary<string, string>? _tags;

	private readonly MetricsSummary? _metricsSummary;

	private Dictionary<string, object?>? _data;

	private string? _origin;

	public SpanId SpanId { get; private set; }

	public SpanId? ParentSpanId { get; private set; }

	public SentryId TraceId { get; private set; }

	public DateTimeOffset StartTimestamp { get; private set; }

	public DateTimeOffset? EndTimestamp { get; private set; }

	public bool IsFinished => false;

	public IReadOnlyDictionary<string, Measurement> Measurements => null;

	public string Operation { get; set; }

	public string? Description { get; set; }

	public SpanStatus? Status { get; set; }

	public bool? IsSampled { get; internal set; }

	public IReadOnlyDictionary<string, string> Tags => null;

	public IReadOnlyDictionary<string, object?> Data => null;

	[Obsolete("Use Data")]
	public IReadOnlyDictionary<string, object?> Extra => null;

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

	[Obsolete("Use SetData")]
	public void SetExtra(string key, object? value)
	{
	}

	public SentrySpan(SpanId? parentSpanId, string operation)
	{
	}

	public SentrySpan(ISpan tracer)
	{
	}

	public SentryTraceHeader GetTraceHeader()
	{
		return null;
	}

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}

	public static SentrySpan FromJson(JsonElement json)
	{
		return null;
	}

	internal void Redact()
	{
	}
}
