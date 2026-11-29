using System.Collections.Generic;

namespace System.Collections.Immutable;

internal sealed class ValuesCollectionAccessor<TKey, TValue> : KeysOrValuesCollectionAccessor<TKey, TValue, TValue> where TKey : notnull where TValue : notnull
{
	internal ValuesCollectionAccessor(IImmutableDictionary<TKey, TValue> dictionary)
		: base((IImmutableDictionary<TKey, TValue>)null, (IEnumerable<TValue>)null)
	{
	}

	public override bool Contains(TValue item)
	{
		return false;
	}
}
