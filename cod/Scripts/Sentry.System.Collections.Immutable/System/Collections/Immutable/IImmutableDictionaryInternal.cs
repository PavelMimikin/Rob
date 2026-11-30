using System.Runtime.CompilerServices;

namespace System.Collections.Immutable
{
	[NullableContext(2)]
	internal interface IImmutableDictionaryInternal<TKey, TValue>
	{
		[NullableContext(1)]
		bool ContainsValue(TValue value);
	}
}
