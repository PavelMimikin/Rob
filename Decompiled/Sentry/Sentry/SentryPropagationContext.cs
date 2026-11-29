using Sentry.Extensibility;
using Sentry.Internal;

namespace Sentry;

internal class SentryPropagationContext
{
	public SentryId TraceId { get; }

	public SpanId SpanId { get; }

	public SpanId? ParentSpanId { get; }

	public DynamicSamplingContext? DynamicSamplingContext { get; private set; }

	public DynamicSamplingContext GetOrCreateDynamicSamplingContext(SentryOptions options, IReplaySession replaySession)
	{
		return null;
	}

	internal SentryPropagationContext(SentryId traceId, SpanId parentSpanId, DynamicSamplingContext? dynamicSamplingContext = null)
	{
	}

	public SentryPropagationContext()
	{
	}

	public SentryPropagationContext(SentryPropagationContext? other)
	{
	}

	public static SentryPropagationContext? CreateFromHeaders(IDiagnosticLogger? logger, SentryTraceHeader? traceHeader, BaggageHeader? baggageHeader, IReplaySession replaySession)
	{
		return null;
	}
}
