using System.Collections.Generic;

internal static class EnumerableExtensions
{
	internal static bool TryGetNonEnumeratedCount<TSource>(this IEnumerable<TSource> source, out int count) where TSource : notnull
	{
		count = default;
		return false;
	}
}
