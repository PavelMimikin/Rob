using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Sentry.Internal.Extensions
{
	internal static class DictionaryExtensions
	{
		[NullableContext(1)]
		public static void AddIfNotNullOrEmpty<TKey>(this IDictionary<TKey, string> dictionary, TKey key, [Nullable(2)] string value)
		{
		}
	}
}
