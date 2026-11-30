using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Sentry.Internal.Extensions
{
	internal static class ReadOnlyDictionaryExtensions
	{
		[NullableContext(1)]
		public static TValue TryGetValue<TKey, TValue>([Nullable(new byte[] { 1, 1, 2 })] this IReadOnlyDictionary<TKey, object> dictionary, TKey key)
		{
			return default(TValue);
		}
	}
}
