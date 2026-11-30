using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Framework.Replication.Enumerable
{
	[IsReadOnly]
	public struct Enumerable<TItem, TEnumerator> : IEnumerable<TItem>, IEnumerable where TEnumerator : struct, IEnumerator<TItem>
	{
		private readonly TEnumerator _enumerator;

		public Enumerable(TEnumerator enumerator)
		{
			_enumerator = default(TEnumerator);
		}

		public TEnumerator GetEnumerator()
		{
			return default(TEnumerator);
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		IEnumerator<TItem> IEnumerable<TItem>.GetEnumerator()
		{
			return null;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
