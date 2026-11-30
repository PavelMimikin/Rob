using System.Collections.Generic;
using System.Runtime.CompilerServices;

internal static class EnumerableExtensions
{
	[NullableContext(1)]
	internal static bool TryGetNonEnumeratedCount<TSource>(this IEnumerable<TSource> source, out int count)
	{
		count = default(int);
		return false;
	}
}
