using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class ConcurrentQueueLite<T> : IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable
	{
		private readonly List<T> _queue;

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

		public void Enqueue(T item)
		{
		}

		[NullableContext(2)]
		public bool TryDequeue([NotNullWhen(true)] out T item)
		{
			item = default(T);
			return false;
		}

		public void Clear()
		{
		}

		[NullableContext(2)]
		public bool TryPeek([NotNullWhen(true)] out T item)
		{
			item = default(T);
			return false;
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
