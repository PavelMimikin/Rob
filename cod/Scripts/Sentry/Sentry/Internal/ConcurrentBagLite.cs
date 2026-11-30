using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class ConcurrentBagLite<T> : IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable
	{
		private readonly List<T> _items;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public bool IsEmpty
		{
			get
			{
				return false;
			}
		}

		public ConcurrentBagLite()
		{
		}

		public ConcurrentBagLite(IEnumerable<T> collection)
		{
		}

		public void Add(T item)
		{
		}

		public void Clear()
		{
		}

		public T[] ToArray()
		{
			return null;
		}

		public IEnumerator<T> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
