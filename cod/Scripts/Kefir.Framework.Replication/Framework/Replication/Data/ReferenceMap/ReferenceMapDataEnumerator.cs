using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;

namespace Framework.Replication.Data.ReferenceMap
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public struct ReferenceMapDataEnumerator<TKey, TValue> : IEnumerator<KeyValuePair<TKey, TValue>>, IEnumerator, IDisposable
	{
		private readonly IEnum<TKey> _enum;

		private readonly List<TValue> _items;

		private readonly int _count;

		private int _index;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1, 1 })]
		public KeyValuePair<TKey, TValue> Current
		{
			[IsReadOnly]
			get;
			[param: System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1, 1 })]
			private set;
		}

		object IEnumerator.Current
		{
			get
			{
				return null;
			}
		}

		public ReferenceMapDataEnumerator(IEnum<TKey> @enum, List<TValue> items)
		{
			_enum = null;
			_items = null;
			_count = 0;
			_index = 0;
			Current = default(KeyValuePair<TKey, TValue>);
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
}
