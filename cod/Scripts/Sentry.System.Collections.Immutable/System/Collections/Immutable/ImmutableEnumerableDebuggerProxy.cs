using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace System.Collections.Immutable
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class ImmutableEnumerableDebuggerProxy<T>
	{
		private readonly IEnumerable<T> _enumerable;

		private T[] _cachedContents;

		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public T[] Contents
		{
			get
			{
				return null;
			}
		}

		public ImmutableEnumerableDebuggerProxy(IEnumerable<T> enumerable)
		{
		}
	}
}
