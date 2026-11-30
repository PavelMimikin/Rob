using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.DataObserver;

namespace Framework.Replication.Provider.DataObserver.Dictionary
{
	[IsReadOnly]
	public struct ChangedItems<T> : IEnumerable<KeyValuePair<T, IDataObserverNode>>, IEnumerable
	{
		public struct Enumerator : IEnumerator<KeyValuePair<T, IDataObserverNode>>, IEnumerator, IDisposable
		{
			[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
			private ObservedNode<T> _node;

			private int _remaining;

			[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1, 1 })]
			public KeyValuePair<T, IDataObserverNode> Current
			{
				[IsReadOnly]
				get;
				[param: System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1, 1 })]
				private set;
			}

			[System.Runtime.CompilerServices.Nullable(1)]
			object IEnumerator.Current
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				get
				{
					return null;
				}
			}

			public Enumerator([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })] ObservedNode<T> node, int count)
			{
				_node = null;
				_remaining = 0;
				Current = default(KeyValuePair<T, IDataObserverNode>);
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

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private readonly ObservedNode<T> _first;

		public readonly int Count;

		public ChangedItems([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })] ObservedNode<T> last, int sinceTick)
		{
			_first = null;
			Count = 0;
		}

		public Enumerator GetEnumerator()
		{
			return default(Enumerator);
		}

		IEnumerator<KeyValuePair<T, IDataObserverNode>> IEnumerable<KeyValuePair<T, IDataObserverNode>>.GetEnumerator()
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
