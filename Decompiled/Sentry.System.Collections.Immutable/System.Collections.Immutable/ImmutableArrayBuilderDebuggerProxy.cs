using System.Diagnostics;

namespace System.Collections.Immutable;

internal sealed class ImmutableArrayBuilderDebuggerProxy<T> where T : notnull
{
	private readonly ImmutableArray<T>.Builder _builder;

	[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
	public T[] A => null;

	public ImmutableArrayBuilderDebuggerProxy(ImmutableArray<T>.Builder builder)
	{
	}
}
