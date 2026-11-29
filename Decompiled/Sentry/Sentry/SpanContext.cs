using Sentry.Protocol;

namespace Sentry;

public class SpanContext : ITraceContext
{
	private string? _origin;

	public SpanId SpanId { get; }

	public SpanId? ParentSpanId { get; }

	public SentryId TraceId { get; }

	public string Operation { get; set; }

	public string? Description { get; }

	public SpanStatus? Status { get; }

	public bool? IsSampled { get; }

	public Instrumenter Instrumenter { get; internal set; }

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

	public SpanContext(string operation, SpanId? spanId = null, SpanId? parentSpanId = null, SentryId? traceId = null, string? description = null, SpanStatus? status = null, bool? isSampled = null)
	{
	}
}
