using System.Runtime.CompilerServices;

namespace Framework.Replication.Collection
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public sealed class IndexedQueue<T>
	{
		private const int _minCapacity = 4;

		private T[] _items;

		private int _head;

		private int _count;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public ref readonly T this[int index]
		{
			get
			{
				throw null;
			}
		}

		public void Enqueue(T item)
		{
		}

		public void Dequeue()
		{
		}

		public void RemoveLast()
		{
		}

		public void Clear()
		{
		}

		private void Grow()
		{
		}
	}
}
