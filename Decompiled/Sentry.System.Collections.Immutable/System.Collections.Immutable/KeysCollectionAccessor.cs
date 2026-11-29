using System.Collections.Generic;

namespace System.Collections.Immutable;

internal sealed class KeysCollectionAccessor<TKey, TValue> : KeysOrValuesCollectionAccessor<TKey, TValue, TKey> where TKey : notnull where TValue : notnull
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
