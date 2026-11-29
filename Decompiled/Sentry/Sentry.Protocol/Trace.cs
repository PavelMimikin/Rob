using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text.Json;
using Sentry.Extensibility;
using Sentry.Internal;

namespace Sentry.Protocol;

public class Trace : ITraceContext, ISentryJsonSerializable, ICloneable<Trace>, IUpdatable<Trace>, IUpdatable
{
	public const string Type = "trace";

	private string? _origin;

	private ConcurrentDictionary<string, object?> _data;

	public SpanId SpanId { get; set; }

	public SpanId? ParentSpanId { get; set; }

	public SentryId TraceId { get; set; }

	public string Operation { get; set; }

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

	public string? Description { get; set; }

	public SpanStatus? Status { get; set; }

	public bool? IsSampled { get; internal set; }

	public IReadOnlyDictionary<string, object?> Data => null;

	public void SetData(string key, object? value)
	{
	}

	internal Trace Clone()
	{
		return null;
	}

	Trace ICloneable<Trace>.Clone()
	{
		return null;
	}

	internal void UpdateFrom(Trace source)
	{
	}

	void IUpdatable.UpdateFrom(object source)
	{
	}

	void IUpdatable<Trace>.UpdateFrom(Trace source)
	{
	}

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}

	public static Trace FromJson(JsonElement json)
	{
		return null;
	}
}
