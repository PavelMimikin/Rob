using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Collection;

namespace Framework.Replication.Provider.DataObserver.Dictionary
{
	[IsReadOnly]
	public struct RemovedKeys<T> : IEnumerable<T>, IEnumerable
	{
		[System.Runtime.CompilerServices.NullableContext(1)]
		[System.Runtime.CompilerServices.Nullable(0)]
		public struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable
		{
			[System.Runtime.CompilerServices.Nullable(new byte[] { 1, 0, 1 })]
			private readonly IndexedQueue<RemovedKey<T>> _removed;

			private readonly int _end;

			private int _index;

			public T Current
			{
				[IsReadOnly]
				get;
				private set; }

			[System.Runtime.CompilerServices.Nullable(2)]
			object IEnumerator.Current
			{
				[System.Runtime.CompilerServices.NullableContext(2)]
				get
				{
					return null;
				}
			}

			public Enumerator([System.Runtime.CompilerServices.Nullable(new byte[] { 1, 0, 1 })] IndexedQueue<RemovedKey<T>> removed, int index, int end)
			{
				_removed = null;
				_end = 0;
				_index = 0;
				Current = default(T);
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
		}

		[System.Runtime.CompilerServices.Nullable(new byte[] { 1, 0, 1 })]
		private readonly IndexedQueue<RemovedKey<T>> _removed;

		private readonly int _first;

		public readonly int Count;

		public RemovedKeys([System.Runtime.CompilerServices.Nullable(new byte[] { 1, 0, 1 })] IndexedQueue<RemovedKey<T>> removed, int sinceTick)
		{
			_removed = null;
			_first = 0;
			Count = 0;
		}

		public Enumerator GetEnumerator()
		{
			return default(Enumerator);
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		IEnumerator<T> IEnumerable<T>.GetEnumerator()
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
