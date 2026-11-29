namespace Sentry;

public class W3CTraceparentHeader
{
	internal const string HttpHeaderName = "traceparent";

	public SentryId TraceId { get; }

	public SpanId SpanId { get; }

	public bool? IsSampled { get; }

	public W3CTraceparentHeader(SentryId traceId, SpanId spanId, bool? isSampled)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
