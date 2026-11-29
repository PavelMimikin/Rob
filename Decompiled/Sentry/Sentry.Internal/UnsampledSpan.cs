namespace Sentry.Internal;

internal sealed class UnsampledSpan : NoOpSpan
{
	public override bool? IsSampled => null;

	public override SpanId SpanId { get; }

	internal UnsampledTransaction Transaction => null;

	public UnsampledSpan(UnsampledTransaction transaction, SpanId? spanId = null)
	{
	}

	public override ISpan StartChild(string operation)
	{
		return null;
	}

	public override SentryTraceHeader GetTraceHeader()
	{
		return null;
	}
}
