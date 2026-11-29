namespace System.Collections.Immutable;

internal static class ImmutableCollectionsPolyfill
{
	internal static ImmutableArray<T> DrainToImmutable<T>(this ImmutableArray<T>.Builder builder) where T : notnull
	{
		return default;
	}
}
