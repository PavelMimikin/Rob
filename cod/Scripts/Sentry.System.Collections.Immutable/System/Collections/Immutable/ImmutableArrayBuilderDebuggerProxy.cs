using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace System.Collections.Immutable
{
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class ImmutableArrayBuilderDebuggerProxy<T>
	{
		private readonly System.Collections.Immutable.ImmutableArray<T>.Builder _builder;

		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public T[] A
		{
			get
			{
				return null;
			}
		}

		public ImmutableArrayBuilderDebuggerProxy(System.Collections.Immutable.ImmutableArray<T>.Builder builder)
		{
		}
	}
}
