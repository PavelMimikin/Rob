using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class SpanExtensions
	{
		public static ISpan StartChild(this ISpan span, string operation, [Nullable(2)] string description)
		{
			return null;
		}

		internal static ISpan StartChild(this ISpan span, SpanContext context)
		{
			return null;
		}

		public static ITransactionTracer GetTransaction(this ISpan span)
		{
			return null;
		}

		internal static ISpan GetDbParentSpan(this ISpan span)
		{
			return null;
		}
	}
}
