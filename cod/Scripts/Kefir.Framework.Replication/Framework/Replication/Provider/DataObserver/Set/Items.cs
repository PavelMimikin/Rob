using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Collection;

namespace Framework.Replication.Provider.DataObserver.Set
{
	[IsReadOnly]
	public struct Items<T> : IEnumerable<T>, IEnumerable
	{
		[System.Runtime.CompilerServices.NullableContext(1)]
		[System.Runtime.CompilerServices.Nullable(0)]
		public struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable
		{
			[System.Runtime.CompilerServices.Nullable(new byte[] { 1, 0, 1 })]
			private readonly RefList<ObservedNode<T>> _items;

			private int _index;

			private int _remaining;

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

			public Enumerator([System.Runtime.CompilerServices.Nullable(new byte[] { 1, 0, 1 })] RefList<ObservedNode<T>> items, int first, int count)
			{
				_items = null;
				_index = 0;
				_remaining = 0;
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
		private readonly RefList<ObservedNode<T>> _items;

		private readonly int _first;

		public readonly int Count;

		public Items([System.Runtime.CompilerServices.Nullable(new byte[] { 1, 0, 1 })] RefList<ObservedNode<T>> items, int last, int sinceTick)
		{
			_items = null;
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
