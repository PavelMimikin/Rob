using System.Runtime.CompilerServices;
using Sentry.Internal;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class DynamicSamplingContextExtensions
	{
		[NullableContext(2)]
		public static DynamicSamplingContext CreateDynamicSamplingContext([Nullable(1)] this BaggageHeader baggage, IReplaySession replaySession = null)
		{
			return null;
		}

		public static DynamicSamplingContext CreateDynamicSamplingContext(this TransactionTracer transaction, SentryOptions options, [Nullable(2)] IReplaySession replaySession)
		{
			return null;
		}

		public static DynamicSamplingContext CreateDynamicSamplingContext(this UnsampledTransaction transaction, SentryOptions options, [Nullable(2)] IReplaySession replaySession)
		{
			return null;
		}

		public static DynamicSamplingContext CreateDynamicSamplingContext(this SentryPropagationContext propagationContext, SentryOptions options, [Nullable(2)] IReplaySession replaySession)
		{
			return null;
		}

		public static DynamicSamplingContext CreateDynamicSamplingContext(this IExternalPropagationContext propagationContext, SentryOptions options, [Nullable(2)] IReplaySession replaySession)
		{
			return null;
		}
	}
}
