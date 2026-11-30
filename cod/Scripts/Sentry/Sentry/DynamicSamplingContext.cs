using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Sentry.Internal;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class DynamicSamplingContext
	{
		private readonly Dictionary<string, string> _items;

		public IReadOnlyDictionary<string, string> Items
		{
			get
			{
				return null;
			}
		}

		public bool IsEmpty
		{
			get
			{
				return false;
			}
		}

		private DynamicSamplingContext(Dictionary<string, string> items)
		{
		}

		public static DynamicSamplingContext Empty()
		{
			return null;
		}

		[NullableContext(2)]
		private DynamicSamplingContext(SentryId traceId, [Nullable(1)] string publicKey, bool? sampled, double? sampleRate = null, double? sampleRand = null, string release = null, string environment = null, string transactionName = null, IReplaySession replaySession = null, string orgId = null)
		{
		}

		public BaggageHeader ToBaggageHeader()
		{
			return null;
		}

		public void SetSampleRate(double sampleRate)
		{
		}

		internal DynamicSamplingContext Clone()
		{
			return null;
		}

		[NullableContext(2)]
		public void SetReplayId(IReplaySession replaySession)
		{
		}

		[NullableContext(2)]
		public static DynamicSamplingContext CreateFromBaggageHeader([Nullable(1)] BaggageHeader baggage, IReplaySession replaySession)
		{
			return null;
		}

		public static DynamicSamplingContext CreateFromTransaction(TransactionTracer transaction, SentryOptions options, [Nullable(2)] IReplaySession replaySession)
		{
			return null;
		}

		public static DynamicSamplingContext CreateFromUnsampledTransaction(UnsampledTransaction transaction, SentryOptions options, [Nullable(2)] IReplaySession replaySession)
		{
			return null;
		}

		public static DynamicSamplingContext CreateFromPropagationContext(SentryPropagationContext propagationContext, SentryOptions options, [Nullable(2)] IReplaySession replaySession)
		{
			return null;
		}

		public static DynamicSamplingContext CreateFromExternalPropagationContext(IExternalPropagationContext propagationContext, SentryOptions options, [Nullable(2)] IReplaySession replaySession)
		{
			return null;
		}
	}
}
