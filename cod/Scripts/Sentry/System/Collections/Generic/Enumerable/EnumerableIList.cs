using System.Runtime.CompilerServices;

namespace System.Collections.Generic.Enumerable
{
	internal static class EnumerableIList
	{
		[NullableContext(1)]
		public static EnumerableIList<T> Create<T>(IList<T> list)
		{
			return default(EnumerableIList<T>);
		}
	}
	[NullableContext(1)]
	[Nullable(0)]
	internal struct EnumerableIList<T> : IEnumerableIList<T>, IEnumerable<T>, IEnumerable, IList<T>, ICollection<T>
	{
		private readonly IList<T> _list;

		[Nullable(new byte[] { 0, 1 })]
		public static EnumerableIList<T> Empty;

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

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		public EnumerableIList(IList<T> list)
		{
			_list = null;
		}

		public EnumeratorIList<T> GetEnumerator()
		{
			return default(EnumeratorIList<T>);
		}

		public static implicit operator EnumerableIList<T>(List<T> list)
		{
			return default(EnumerableIList<T>);
		}

		public static implicit operator EnumerableIList<T>(T[] array)
		{
			return default(EnumerableIList<T>);
		}

		public void Add(T item)
		{
		}

		public void Clear()
		{
		}

		public bool Contains(T item)
		{
			return false;
		}

		public void CopyTo(T[] array, int arrayIndex)
		{
		}

		public int IndexOf(T item)
		{
			return 0;
		}

		public void Insert(int index, T item)
		{
		}

		public bool Remove(T item)
		{
			return false;
		}

		public void RemoveAt(int index)
		{
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			return null;
		}
	}
}
