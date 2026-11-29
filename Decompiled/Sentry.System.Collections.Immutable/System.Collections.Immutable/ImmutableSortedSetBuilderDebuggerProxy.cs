using System.Diagnostics;

namespace System.Collections.Immutable;

internal class ImmutableSortedSetBuilderDebuggerProxy<T> where T : notnull
{
	private readonly ImmutableSortedSet<T>.Builder _set;

	[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
	public T[] Contents => null;

	public ImmutableSortedSetBuilderDebuggerProxy(ImmutableSortedSet<T>.Builder builder)
	{
	}
}
