using System.Collections.Generic;
using System.Diagnostics;

namespace System.Collections.Immutable;

internal class ImmutableEnumerableDebuggerProxy<T> where T : notnull
{
	private readonly IEnumerable<T> _enumerable;

	private T[] _cachedContents;

	[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
	public T[] Contents => null;

	public ImmutableEnumerableDebuggerProxy(IEnumerable<T> enumerable)
	{
	}
}
