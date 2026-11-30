using System.Runtime.CompilerServices;
using Sentry.Protocol;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	public class TransactionContext : SpanContext, ITransactionContext, ITraceContext
	{
		[CompilerGenerated]
		private readonly bool? _003CIsParentSampled_003Ek__BackingField;

		public string Name { get; set; }

		public TransactionNameSource NameSource { get; set; }

		public bool? IsParentSampled
		{
			[CompilerGenerated]
			get
			{
				return _003CIsParentSampled_003Ek__BackingField;
			}
		}

		public TransactionContext(string name, string operation, SpanId? spanId = null, SpanId? parentSpanId = null, SentryId? traceId = null, [Nullable(2)] string description = "", SpanStatus? status = null, bool? isSampled = null, bool? isParentSampled = null, TransactionNameSource nameSource = TransactionNameSource.Custom)
			: base(null)
		{
		}

		internal TransactionContext(string name, string operation, SentryTraceHeader traceHeader)
			: base(null)
		{
		}
	}
}
