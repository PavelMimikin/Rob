namespace Sentry.Internal;

internal static class TransactionExtensions
{
	public static DynamicSamplingContext GetDynamicSamplingContext(this ITransactionTracer transaction)
	{
		return null;
	}
}
