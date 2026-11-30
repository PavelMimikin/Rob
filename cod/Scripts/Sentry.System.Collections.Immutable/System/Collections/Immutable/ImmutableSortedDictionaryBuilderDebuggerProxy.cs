using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace System.Collections.Immutable
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class ImmutableSortedDictionaryBuilderDebuggerProxy<TKey, TValue>
	{
		private readonly ImmutableSortedDictionary<TKey, TValue>.Builder _map;

		private KeyValuePair<TKey, TValue>[] _contents;

		[Nullable(new byte[] { 1, 0, 1, 1 })]
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public KeyValuePair<TKey, TValue>[] Contents
		{
			get
			{
				return null;
			}
		}

		public ImmutableSortedDictionaryBuilderDebuggerProxy(ImmutableSortedDictionary<TKey, TValue>.Builder map)
		{
		}
	}
}
