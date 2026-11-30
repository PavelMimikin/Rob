using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace System.Collections.Immutable
{
	[NullableContext(1)]
	[Nullable(new byte[] { 0, 1, 1, 1 })]
	internal sealed class KeysCollectionAccessor<TKey, TValue> : KeysOrValuesCollectionAccessor<TKey, TValue, TKey>
	{
		internal KeysCollectionAccessor(IImmutableDictionary<TKey, TValue> dictionary)
			: base((IImmutableDictionary<TKey, TValue>)null, (IEnumerable<TKey>)null)
		{
		}

		public override bool Contains(TKey item)
		{
			return false;
		}
	}
}
