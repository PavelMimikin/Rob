namespace UI.InfiniteScroll
{
	public class SlidingList<T>
	{
		private readonly T[] _array;

		private int _firstIndex;

		private int _lastIndex;

		public T this[int index]
		{
			get
			{
				return default(T);
			}
			set
			{
			}
		}

		public T Last
		{
			get
			{
				return default(T);
			}
		}

		public int Count
		{
			get
			{
				return 0;
			}
		}

		private int FirstIndex
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		private int LastIndex
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int Capacity
		{
			get
			{
				return 0;
			}
		}

		public SlidingList(int capacity)
		{
		}

		public void AddFirst(T item)
		{
		}

		public void AddLast(T item)
		{
		}

		public void RemoveFirst()
		{
		}

		public void RemoveLast()
		{
		}

		public ref T Get(int index)
		{
			throw null;
		}
	}
}
