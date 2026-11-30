using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace System.Collections.Immutable
{
	[NullableContext(1)]
	[Nullable(new byte[] { 0, 1, 1, 1 })]
	internal sealed class ValuesCollectionAccessor<TKey, TValue> : KeysOrValuesCollectionAccessor<TKey, TValue, TValue>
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
}
