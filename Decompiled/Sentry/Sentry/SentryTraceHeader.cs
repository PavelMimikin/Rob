namespace Sentry;

public class SentryTraceHeader
{
	internal const string HttpHeaderName = "sentry-trace";

	internal static readonly SentryTraceHeader Empty;

	public SentryId TraceId { get; }

	public SpanId SpanId { get; }

	public bool? IsSampled { get; }

	public SentryTraceHeader(SentryId traceId, SpanId spanSpanId, bool? isSampled)
	{
	}

	public override string ToString()
	{
		return null;
	}

	public static SentryTraceHeader Parse(string value)
	{
		return null;
	}
}
