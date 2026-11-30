using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal struct HashableGrowableArray<T> : IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T>, IEquatable<HashableGrowableArray<T>>
	{
		[Nullable(new byte[] { 0, 1 })]
		private GrowableArray<T> _items;

		private int _hashCode;

		private bool _sealed;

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

		public HashableGrowableArray(int capacity)
		{
			_items = default(GrowableArray<T>);
			_hashCode = 0;
			_sealed = false;
		}

		public void Seal()
		{
		}

		public void Trim(int maxWaste)
		{
		}

		public void Add(T item)
		{
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public bool Equals([Nullable(new byte[] { 0, 1 })] HashableGrowableArray<T> other)
		{
			return false;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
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
