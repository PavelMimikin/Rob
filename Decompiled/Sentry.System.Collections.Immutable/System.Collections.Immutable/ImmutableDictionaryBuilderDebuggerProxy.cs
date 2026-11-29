using System.Collections.Generic;
using System.Diagnostics;

namespace System.Collections.Immutable;

internal class ImmutableDictionaryBuilderDebuggerProxy<TKey, TValue> where TKey : notnull where TValue : notnull
{
	private readonly ImmutableDictionary<TKey, TValue>.Builder _map;

	private KeyValuePair<TKey, TValue>[] _contents;

	[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
	public KeyValuePair<TKey, TValue>[] Contents => null;

	public ImmutableDictionaryBuilderDebuggerProxy(ImmutableDictionary<TKey, TValue>.Builder map)
	{
	}
}
