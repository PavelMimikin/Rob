using System;
using System.Collections.Generic;
using Sentry.Protocol;

namespace Sentry.Internal;

internal class NoOpSpan : ISpan, ISpanData, ITraceContext, IHasData, IHasTags, IHasExtra, IDisposable
{
	public static ISpan Instance { get; }

	public virtual SpanId SpanId => default;

	public SpanId? ParentSpanId => null;

	public virtual SentryId TraceId => default;

	public virtual bool? IsSampled => null;

	public IReadOnlyDictionary<string, string> Tags => null;

	public IReadOnlyDictionary<string, object?> Extra => null;

	public IReadOnlyDictionary<string, object?> Data => null;

	public DateTimeOffset StartTimestamp => default;

	public DateTimeOffset? EndTimestamp => null;

	public virtual bool IsFinished => false;

	public virtual string Operation
	{
		get
		{
			return null;
		}
		set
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
		set
		{
		}
	}

	public IReadOnlyDictionary<string, Measurement> Measurements => null;

	public string? Origin { get; set; }

	protected NoOpSpan()
	{
	}

	public virtual ISpan StartChild(string operation)
	{
		return null;
	}

	public virtual void Finish()
	{
	}

	public virtual void Finish(SpanStatus status)
	{
	}

	public virtual void Finish(Exception exception, SpanStatus status)
	{
	}

	public virtual void Finish(Exception exception)
	{
	}

	public void SetTag(string key, string value)
	{
	}

	public void UnsetTag(string key)
	{
	}

	public void SetExtra(string key, object? value)
	{
	}

	public void SetData(string key, object? value)
	{
	}

	public virtual SentryTraceHeader GetTraceHeader()
	{
		return null;
	}

	public void SetMeasurement(string name, Measurement measurement)
	{
	}

	public void Dispose()
	{
	}
}
