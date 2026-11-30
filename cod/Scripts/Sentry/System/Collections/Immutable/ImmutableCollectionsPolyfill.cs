using System.Runtime.CompilerServices;

namespace System.Collections.Immutable
{
	internal static class ImmutableCollectionsPolyfill
	{
		[NullableContext(1)]
		internal static System.Collections.Immutable.ImmutableArray<T> DrainToImmutable<T>(this System.Collections.Immutable.ImmutableArray<T>.Builder builder)
		{
			return default(System.Collections.Immutable.ImmutableArray<T>);
		}
	}
}
