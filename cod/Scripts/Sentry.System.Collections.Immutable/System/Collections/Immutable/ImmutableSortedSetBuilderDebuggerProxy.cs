using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace System.Collections.Immutable
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class ImmutableSortedSetBuilderDebuggerProxy<T>
	{
		private readonly ImmutableSortedSet<T>.Builder _set;

		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public T[] Contents
		{
			get
			{
				return null;
			}
		}

		public ImmutableSortedSetBuilderDebuggerProxy(ImmutableSortedSet<T>.Builder builder)
		{
		}
	}
}
