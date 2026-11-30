using System.Runtime.CompilerServices;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class UnsampledSpan : NoOpSpan
	{
		[CompilerGenerated]
		private readonly SpanId _003CSpanId_003Ek__BackingField;

		public override bool? IsSampled
		{
			get
			{
				return null;
			}
		}

		public override SpanId SpanId
		{
			[CompilerGenerated]
			get
			{
				return _003CSpanId_003Ek__BackingField;
			}
		}

		internal UnsampledTransaction Transaction
		{
			get
			{
				return null;
			}
		}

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
}
