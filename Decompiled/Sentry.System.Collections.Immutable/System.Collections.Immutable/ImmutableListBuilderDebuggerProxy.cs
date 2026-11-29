using System.Diagnostics;

namespace System.Collections.Immutable;

internal class ImmutableListBuilderDebuggerProxy<T> where T : notnull
{
	private readonly ImmutableList<T>.Builder _list;

	private T[] _cachedContents;

	[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
	public T[] Contents => null;

	public ImmutableListBuilderDebuggerProxy(ImmutableList<T>.Builder builder)
	{
	}
}
