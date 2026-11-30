using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal struct GrowableArray<T> : IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T>
	{
		[Nullable(0)]
		public struct GrowableArrayEnumerator : IEnumerator<T>, IEnumerator, IDisposable
		{
			private int cur;

			private int end;

			private T[] array;

			object IEnumerator.Current
			{
				get
				{
					return null;
				}
			}

			public T Current
			{
				get
				{
					return default(T);
				}
			}

			public bool MoveNext()
			{
				return false;
			}

			public void Reset()
			{
			}

			public void Dispose()
			{
			}

			internal GrowableArrayEnumerator([Nullable(new byte[] { 0, 1 })] GrowableArray<T> growableArray)
			{
				cur = 0;
				end = 0;
				array = null;
			}
		}

		private T[] array;

		private int arrayLength;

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

		public bool Empty
		{
			get
			{
				return false;
			}
		}

		public bool EmptyCapacity
		{
			get
			{
				return false;
			}
		}

		public T[] UnderlyingArray
		{
			get
			{
				return null;
			}
		}

		public GrowableArray(int initialSize)
		{
			array = null;
			arrayLength = 0;
		}

		public void Reserve(int size)
		{
		}

		public void Clear()
		{
		}

		public void Add(T item)
		{
		}

		public void AddRange(IEnumerable<T> items)
		{
		}

		public void Insert(int index, T item)
		{
		}

		public void RemoveRange(int index, int count)
		{
		}

		public void Trim(int maxWaste)
		{
		}

		public override string ToString()
		{
			return null;
		}

		public GrowableArray<T1> Foreach<T1>(Func<T, T1> func)
		{
			return default(GrowableArray<T1>);
		}

		public bool Search<Key>(Key key, int startIndex, Func<Key, T, int> compare, ref int index)
		{
			return false;
		}

		private void Realloc(int minSize)
		{
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		public IEnumerator<T> GetEnumerator()
		{
			return null;
		}
	}
}
