using System.Runtime.CompilerServices;

namespace Sentry.Internal
{
	internal static class TransactionExtensions
	{
		[NullableContext(1)]
		public static DynamicSamplingContext GetDynamicSamplingContext(this ITransactionTracer transaction)
		{
			return null;
		}
	}
}
