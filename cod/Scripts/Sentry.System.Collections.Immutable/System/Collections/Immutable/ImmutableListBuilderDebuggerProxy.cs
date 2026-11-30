using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace System.Collections.Immutable
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class ImmutableListBuilderDebuggerProxy<T>
	{
		private readonly ImmutableList<T>.Builder _list;

		private T[] _cachedContents;

		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public T[] Contents
		{
			get
			{
				return null;
			}
		}

		public ImmutableListBuilderDebuggerProxy(ImmutableList<T>.Builder builder)
		{
		}
	}
}
