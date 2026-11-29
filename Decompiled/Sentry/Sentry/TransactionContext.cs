using Sentry.Protocol;

namespace Sentry;

public class TransactionContext : SpanContext, ITransactionContext, ITraceContext
{
	public string Name { get; set; }

	public TransactionNameSource NameSource { get; set; }

	public bool? IsParentSampled { get; }

	public TransactionContext(string name, string operation, SpanId? spanId = null, SpanId? parentSpanId = null, SentryId? traceId = null, string? description = "", SpanStatus? status = null, bool? isSampled = null, bool? isParentSampled = null, TransactionNameSource nameSource = TransactionNameSource.Custom)
		: base(null)
	{
	}

	internal TransactionContext(string name, string operation, SentryTraceHeader traceHeader)
		: base(null)
	{
	}
}
