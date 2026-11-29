using System.Collections.Generic;
using Sentry.Internal;

namespace Sentry;

internal class DynamicSamplingContext
{
	private readonly Dictionary<string, string> _items;

	public IReadOnlyDictionary<string, string> Items => null;

	public bool IsEmpty => false;

	private DynamicSamplingContext(Dictionary<string, string> items)
	{
	}

	public static DynamicSamplingContext Empty()
	{
		return null;
	}

	private DynamicSamplingContext(SentryId traceId, string publicKey, bool? sampled, double? sampleRate = null, double? sampleRand = null, string? release = null, string? environment = null, string? transactionName = null, IReplaySession? replaySession = null, string? orgId = null)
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

	public void SetReplayId(IReplaySession? replaySession)
	{
	}

	public static DynamicSamplingContext? CreateFromBaggageHeader(BaggageHeader baggage, IReplaySession? replaySession)
	{
		return null;
	}

	public static DynamicSamplingContext CreateFromTransaction(TransactionTracer transaction, SentryOptions options, IReplaySession? replaySession)
	{
		return null;
	}

	public static DynamicSamplingContext CreateFromUnsampledTransaction(UnsampledTransaction transaction, SentryOptions options, IReplaySession? replaySession)
	{
		return null;
	}

	public static DynamicSamplingContext CreateFromPropagationContext(SentryPropagationContext propagationContext, SentryOptions options, IReplaySession? replaySession)
	{
		return null;
	}

	public static DynamicSamplingContext CreateFromExternalPropagationContext(IExternalPropagationContext propagationContext, SentryOptions options, IReplaySession? replaySession)
	{
		return null;
	}
}
