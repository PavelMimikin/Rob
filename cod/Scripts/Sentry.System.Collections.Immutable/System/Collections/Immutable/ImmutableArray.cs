using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.Versioning;

namespace System.Collections.Immutable
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class ImmutableArray
	{
		internal static readonly byte[] TwoElementArray;

		[NullableContext(2)]
		public static System.Collections.Immutable.ImmutableArray<T> Create<T>()
		{
			return default(System.Collections.Immutable.ImmutableArray<T>);
		}

		public static System.Collections.Immutable.ImmutableArray<T> Create<T>(T item)
		{
			return default(System.Collections.Immutable.ImmutableArray<T>);
		}

		public static System.Collections.Immutable.ImmutableArray<T> Create<T>(T item1, T item2)
		{
			return default(System.Collections.Immutable.ImmutableArray<T>);
		}

		public static System.Collections.Immutable.ImmutableArray<T> Create<T>(T item1, T item2, T item3)
		{
			return default(System.Collections.Immutable.ImmutableArray<T>);
		}

		public static System.Collections.Immutable.ImmutableArray<T> Create<T>(T item1, T item2, T item3, T item4)
		{
			return default(System.Collections.Immutable.ImmutableArray<T>);
		}

		public static System.Collections.Immutable.ImmutableArray<T> CreateRange<T>(IEnumerable<T> items)
		{
			return default(System.Collections.Immutable.ImmutableArray<T>);
		}

		[NullableContext(2)]
		public static System.Collections.Immutable.ImmutableArray<T> Create<T>([Nullable(new byte[] { 2, 1 })] params T[] items)
		{
			return default(System.Collections.Immutable.ImmutableArray<T>);
		}

		public static System.Collections.Immutable.ImmutableArray<T> Create<T>(T[] items, int start, int length)
		{
			return default(System.Collections.Immutable.ImmutableArray<T>);
		}

		[NullableContext(2)]
		public static System.Collections.Immutable.ImmutableArray<T> Create<T>([Nullable(new byte[] { 0, 1 })] System.Collections.Immutable.ImmutableArray<T> items, int start, int length)
		{
			return default(System.Collections.Immutable.ImmutableArray<T>);
		}

		[NullableContext(2)]
		public static System.Collections.Immutable.ImmutableArray<TResult> CreateRange<TSource, TResult>([Nullable(new byte[] { 0, 1 })] System.Collections.Immutable.ImmutableArray<TSource> items, [Nullable(1)] Func<TSource, TResult> selector)
		{
			return default(System.Collections.Immutable.ImmutableArray<TResult>);
		}

		[NullableContext(2)]
		public static System.Collections.Immutable.ImmutableArray<TResult> CreateRange<TSource, TResult>([Nullable(new byte[] { 0, 1 })] System.Collections.Immutable.ImmutableArray<TSource> items, int start, int length, [Nullable(1)] Func<TSource, TResult> selector)
		{
			return default(System.Collections.Immutable.ImmutableArray<TResult>);
		}

		[NullableContext(2)]
		public static System.Collections.Immutable.ImmutableArray<TResult> CreateRange<TSource, TArg, TResult>([Nullable(new byte[] { 0, 1 })] System.Collections.Immutable.ImmutableArray<TSource> items, [Nullable(1)] Func<TSource, TArg, TResult> selector, [Nullable(1)] TArg arg)
		{
			return default(System.Collections.Immutable.ImmutableArray<TResult>);
		}

		[NullableContext(2)]
		public static System.Collections.Immutable.ImmutableArray<TResult> CreateRange<TSource, TArg, TResult>([Nullable(new byte[] { 0, 1 })] System.Collections.Immutable.ImmutableArray<TSource> items, int start, int length, [Nullable(1)] Func<TSource, TArg, TResult> selector, [Nullable(1)] TArg arg)
		{
			return default(System.Collections.Immutable.ImmutableArray<TResult>);
		}

		public static System.Collections.Immutable.ImmutableArray<T>.Builder CreateBuilder<T>()
		{
			return null;
		}

		public static System.Collections.Immutable.ImmutableArray<T>.Builder CreateBuilder<T>(int initialCapacity)
		{
			return null;
		}

		public static System.Collections.Immutable.ImmutableArray<TSource> ToImmutableArray<TSource>(this IEnumerable<TSource> items)
		{
			return default(System.Collections.Immutable.ImmutableArray<TSource>);
		}

		public static System.Collections.Immutable.ImmutableArray<TSource> ToImmutableArray<TSource>(this System.Collections.Immutable.ImmutableArray<TSource>.Builder builder)
		{
			return default(System.Collections.Immutable.ImmutableArray<TSource>);
		}

		public static int BinarySearch<T>([Nullable(new byte[] { 0, 1 })] this System.Collections.Immutable.ImmutableArray<T> array, T value)
		{
			return 0;
		}

		public static int BinarySearch<T>([Nullable(new byte[] { 0, 1 })] this System.Collections.Immutable.ImmutableArray<T> array, T value, [Nullable(new byte[] { 2, 1 })] IComparer<T> comparer)
		{
			return 0;
		}

		public static int BinarySearch<T>([Nullable(new byte[] { 0, 1 })] this System.Collections.Immutable.ImmutableArray<T> array, int index, int length, T value)
		{
			return 0;
		}

		public static int BinarySearch<T>([Nullable(new byte[] { 0, 1 })] this System.Collections.Immutable.ImmutableArray<T> array, int index, int length, T value, [Nullable(new byte[] { 2, 1 })] IComparer<T> comparer)
		{
			return 0;
		}
	}
	[NullableContext(1)]
	[Nullable(0)]
	[DebuggerDisplay("{DebuggerDisplay,nq}")]
	[System.Runtime.Versioning.NonVersionable]
	internal struct ImmutableArray<T> : IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T>, IList<T>, ICollection<T>, IEquatable<System.Collections.Immutable.ImmutableArray<T>>, IList, ICollection, IImmutableArray, IStructuralComparable, IStructuralEquatable, IImmutableList<T>
	{
		[Nullable(0)]
		[DebuggerDisplay("Count = {Count}")]
		[DebuggerTypeProxy(typeof(ImmutableArrayBuilderDebuggerProxy<>))]
		public sealed class Builder : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IReadOnlyList<T>, IReadOnlyCollection<T>
		{
			[CompilerGenerated]
			private sealed class _003CGetEnumerator_003Ed__50 : IEnumerator<T>, IEnumerator, IDisposable
			{
				private int _003C_003E1__state;

				private T _003C_003E2__current;

				public Builder _003C_003E4__this;

				private int _003Ci_003E5__2;

				T IEnumerator<T>.Current
				{
					[DebuggerHidden]
					get
					{
						return default(T);
					}
				}

				object IEnumerator.Current
				{
					[DebuggerHidden]
					get
					{
						return null;
					}
				}

				[DebuggerHidden]
				public _003CGetEnumerator_003Ed__50(int _003C_003E1__state)
				{
				}

				[DebuggerHidden]
				void IDisposable.Dispose()
				{
				}

				private bool MoveNext()
				{
					return false;
				}

				bool IEnumerator.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					return this.MoveNext();
				}

				[DebuggerHidden]
				void IEnumerator.Reset()
				{
				}
			}

			private T[] _elements;

			private int _count;

			public int Capacity
			{
				get
				{
					return 0;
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
				set
				{
				}
			}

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

			bool ICollection<T>.IsReadOnly
			{
				get
				{
					return false;
				}
			}

			internal Builder(int capacity)
			{
			}

			internal Builder()
			{
			}

			private static void ThrowIndexOutOfRangeException()
			{
			}

			public ref T ItemRef(int index)
			{
				throw null;
			}

			public System.Collections.Immutable.ImmutableArray<T> ToImmutable()
			{
				return default(System.Collections.Immutable.ImmutableArray<T>);
			}

			public System.Collections.Immutable.ImmutableArray<T> MoveToImmutable()
			{
				return default(System.Collections.Immutable.ImmutableArray<T>);
			}

			public void Clear()
			{
			}

			public void Insert(int index, T item)
			{
			}

			public void Add(T item)
			{
			}

			public void AddRange(IEnumerable<T> items)
			{
			}

			public void AddRange(params T[] items)
			{
			}

			public void AddRange<TDerived>(TDerived[] items) where TDerived : T
			{
			}

			public void AddRange(T[] items, int length)
			{
			}

			public void AddRange([Nullable(new byte[] { 0, 1 })] System.Collections.Immutable.ImmutableArray<T> items)
			{
			}

			public void AddRange([Nullable(new byte[] { 0, 1 })] System.Collections.Immutable.ImmutableArray<T> items, int length)
			{
			}

			[NullableContext(0)]
			public void AddRange<TDerived>([Nullable(new byte[] { 0, 1 })] System.Collections.Immutable.ImmutableArray<TDerived> items) where TDerived : T
			{
			}

			public void AddRange([Nullable(new byte[] { 1, 0 })] Builder items)
			{
			}

			public void AddRange<TDerived>(System.Collections.Immutable.ImmutableArray<TDerived>.Builder items) where TDerived : T
			{
			}

			public bool Remove(T element)
			{
				return false;
			}

			public void RemoveAt(int index)
			{
			}

			public bool Contains(T item)
			{
				return false;
			}

			public T[] ToArray()
			{
				return null;
			}

			public void CopyTo(T[] array, int index)
			{
			}

			private void EnsureCapacity(int capacity)
			{
			}

			public int IndexOf(T item)
			{
				return 0;
			}

			public int IndexOf(T item, int startIndex)
			{
				return 0;
			}

			public int IndexOf(T item, int startIndex, int count)
			{
				return 0;
			}

			public int IndexOf(T item, int startIndex, int count, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<T> equalityComparer)
			{
				return 0;
			}

			public int LastIndexOf(T item)
			{
				return 0;
			}

			public int LastIndexOf(T item, int startIndex)
			{
				return 0;
			}

			public int LastIndexOf(T item, int startIndex, int count)
			{
				return 0;
			}

			public int LastIndexOf(T item, int startIndex, int count, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<T> equalityComparer)
			{
				return 0;
			}

			public void Reverse()
			{
			}

			public void Sort()
			{
			}

			public void Sort(Comparison<T> comparison)
			{
			}

			public void Sort([Nullable(new byte[] { 2, 1 })] IComparer<T> comparer)
			{
			}

			public void Sort(int index, int count, [Nullable(new byte[] { 2, 1 })] IComparer<T> comparer)
			{
			}

			[IteratorStateMachine(typeof(System.Collections.Immutable.ImmutableArray<>.Builder._003CGetEnumerator_003Ed__50))]
			public IEnumerator<T> GetEnumerator()
			{
				return null;
			}

			IEnumerator<T> IEnumerable<T>.GetEnumerator()
			{
				return null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}

			private void AddRange<TDerived>(TDerived[] items, int length) where TDerived : T
			{
			}
		}

		[Nullable(0)]
		public struct Enumerator
		{
			private readonly T[] _array;

			private int _index;

			public T Current
			{
				get
				{
					return default(T);
				}
			}

			internal Enumerator(T[] array)
			{
				_array = null;
				_index = 0;
			}

			public bool MoveNext()
			{
				return false;
			}
		}

		private class EnumeratorObject : IEnumerator<T>, IEnumerator, IDisposable
		{
			private static readonly IEnumerator<T> s_EmptyEnumerator;

			private readonly T[] _array;

			private int _index;

			public T Current
			{
				get
				{
					return default(T);
				}
			}

			object IEnumerator.Current
			{
				get
				{
					return null;
				}
			}

			private EnumeratorObject(T[] array)
			{
			}

			public bool MoveNext()
			{
				return false;
			}

			void IEnumerator.Reset()
			{
			}

			public void Dispose()
			{
			}

			internal static IEnumerator<T> Create(T[] array)
			{
				return null;
			}
		}

		[Nullable(new byte[] { 0, 1 })]
		public static readonly System.Collections.Immutable.ImmutableArray<T> Empty;

		[Nullable(new byte[] { 2, 1 })]
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		internal T[] array;

		T IList<T>.this[int index]
		{
			get
			{
				return default(T);
			}
			set
			{
			}
		}

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		bool ICollection<T>.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		int ICollection<T>.Count
		{
			get
			{
				return 0;
			}
		}

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		int IReadOnlyCollection<T>.Count
		{
			get
			{
				return 0;
			}
		}

		T IReadOnlyList<T>.this[int index]
		{
			get
			{
				return default(T);
			}
		}

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		bool IList.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		int ICollection.Count
		{
			get
			{
				return 0;
			}
		}

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		object ICollection.SyncRoot
		{
			get
			{
				return null;
			}
		}

		[Nullable(2)]
		object IList.this[int index]
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public T this[int index]
		{
			[System.Runtime.Versioning.NonVersionable]
			get
			{
				return default(T);
			}
		}

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public bool IsEmpty
		{
			[System.Runtime.Versioning.NonVersionable]
			get
			{
				return false;
			}
		}

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public int Length
		{
			[System.Runtime.Versioning.NonVersionable]
			get
			{
				return 0;
			}
		}

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public bool IsDefault
		{
			get
			{
				return false;
			}
		}

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public bool IsDefaultOrEmpty
		{
			get
			{
				return false;
			}
		}

		[Nullable(2)]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		Array IImmutableArray.Array
		{
			get
			{
				return null;
			}
		}

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string DebuggerDisplay
		{
			get
			{
				return null;
			}
		}

		public ReadOnlySpan<T> AsSpan()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnlySpan<T>);
		}

		public ReadOnlyMemory<T> AsMemory()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnlyMemory<T>);
		}

		public int IndexOf(T item)
		{
			return 0;
		}

		public int IndexOf(T item, int startIndex, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<T> equalityComparer)
		{
			return 0;
		}

		public int IndexOf(T item, int startIndex)
		{
			return 0;
		}

		public int IndexOf(T item, int startIndex, int count)
		{
			return 0;
		}

		public int IndexOf(T item, int startIndex, int count, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<T> equalityComparer)
		{
			return 0;
		}

		public int LastIndexOf(T item)
		{
			return 0;
		}

		public int LastIndexOf(T item, int startIndex)
		{
			return 0;
		}

		public int LastIndexOf(T item, int startIndex, int count)
		{
			return 0;
		}

		public int LastIndexOf(T item, int startIndex, int count, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<T> equalityComparer)
		{
			return 0;
		}

		public bool Contains(T item)
		{
			return false;
		}

		public System.Collections.Immutable.ImmutableArray<T> Insert(int index, T item)
		{
			return default(System.Collections.Immutable.ImmutableArray<T>);
		}

		public System.Collections.Immutable.ImmutableArray<T> InsertRange(int index, IEnumerable<T> items)
		{
			return default(System.Collections.Immutable.ImmutableArray<T>);
		}

		public System.Collections.Immutable.ImmutableArray<T> InsertRange(int index, [Nullable(new byte[] { 0, 1 })] System.Collections.Immutable.ImmutableArray<T> items)
		{
			return default(System.Collections.Immutable.ImmutableArray<T>);
		}

		public System.Collections.Immutable.ImmutableArray<T> Add(T item)
		{
			return default(System.Collections.Immutable.ImmutableArray<T>);
		}

		public System.Collections.Immutable.ImmutableArray<T> AddRange(IEnumerable<T> items)
		{
			return default(System.Collections.Immutable.ImmutableArray<T>);
		}

		public System.Collections.Immutable.ImmutableArray<T> AddRange([Nullable(new byte[] { 0, 1 })] System.Collections.Immutable.ImmutableArray<T> items)
		{
			return default(System.Collections.Immutable.ImmutableArray<T>);
		}

		public System.Collections.Immutable.ImmutableArray<T> SetItem(int index, T item)
		{
			return default(System.Collections.Immutable.ImmutableArray<T>);
		}

		public System.Collections.Immutable.ImmutableArray<T> Replace(T oldValue, T newValue)
		{
			return default(System.Collections.Immutable.ImmutableArray<T>);
		}

		public System.Collections.Immutable.ImmutableArray<T> Replace(T oldValue, T newValue, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<T> equalityComparer)
		{
			return default(System.Collections.Immutable.ImmutableArray<T>);
		}

		public System.Collections.Immutable.ImmutableArray<T> Remove(T item)
		{
			return default(System.Collections.Immutable.ImmutableArray<T>);
		}

		public System.Collections.Immutable.ImmutableArray<T> Remove(T item, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<T> equalityComparer)
		{
			return default(System.Collections.Immutable.ImmutableArray<T>);
		}

		public System.Collections.Immutable.ImmutableArray<T> RemoveAt(int index)
		{
			return default(System.Collections.Immutable.ImmutableArray<T>);
		}

		public System.Collections.Immutable.ImmutableArray<T> RemoveRange(int index, int length)
		{
			return default(System.Collections.Immutable.ImmutableArray<T>);
		}

		public System.Collections.Immutable.ImmutableArray<T> RemoveRange(IEnumerable<T> items)
		{
			return default(System.Collections.Immutable.ImmutableArray<T>);
		}

		public System.Collections.Immutable.ImmutableArray<T> RemoveRange(IEnumerable<T> items, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<T> equalityComparer)
		{
			return default(System.Collections.Immutable.ImmutableArray<T>);
		}

		public System.Collections.Immutable.ImmutableArray<T> RemoveRange([Nullable(new byte[] { 0, 1 })] System.Collections.Immutable.ImmutableArray<T> items)
		{
			return default(System.Collections.Immutable.ImmutableArray<T>);
		}

		public System.Collections.Immutable.ImmutableArray<T> RemoveRange([Nullable(new byte[] { 0, 1 })] System.Collections.Immutable.ImmutableArray<T> items, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<T> equalityComparer)
		{
			return default(System.Collections.Immutable.ImmutableArray<T>);
		}

		public System.Collections.Immutable.ImmutableArray<T> RemoveAll(Predicate<T> match)
		{
			return default(System.Collections.Immutable.ImmutableArray<T>);
		}

		public System.Collections.Immutable.ImmutableArray<T> Clear()
		{
			return default(System.Collections.Immutable.ImmutableArray<T>);
		}

		public System.Collections.Immutable.ImmutableArray<T> Sort()
		{
			return default(System.Collections.Immutable.ImmutableArray<T>);
		}

		public System.Collections.Immutable.ImmutableArray<T> Sort(Comparison<T> comparison)
		{
			return default(System.Collections.Immutable.ImmutableArray<T>);
		}

		public System.Collections.Immutable.ImmutableArray<T> Sort([Nullable(new byte[] { 2, 1 })] IComparer<T> comparer)
		{
			return default(System.Collections.Immutable.ImmutableArray<T>);
		}

		public System.Collections.Immutable.ImmutableArray<T> Sort(int index, int count, [Nullable(new byte[] { 2, 1 })] IComparer<T> comparer)
		{
			return default(System.Collections.Immutable.ImmutableArray<T>);
		}

		public IEnumerable<TResult> OfType<TResult>()
		{
			return null;
		}

		void IList<T>.Insert(int index, T item)
		{
		}

		void IList<T>.RemoveAt(int index)
		{
		}

		void ICollection<T>.Add(T item)
		{
		}

		void ICollection<T>.Clear()
		{
		}

		bool ICollection<T>.Remove(T item)
		{
			return false;
		}

		IImmutableList<T> IImmutableList<T>.Clear()
		{
			return null;
		}

		IImmutableList<T> IImmutableList<T>.Add(T value)
		{
			return null;
		}

		IImmutableList<T> IImmutableList<T>.AddRange(IEnumerable<T> items)
		{
			return null;
		}

		IImmutableList<T> IImmutableList<T>.Insert(int index, T element)
		{
			return null;
		}

		IImmutableList<T> IImmutableList<T>.InsertRange(int index, IEnumerable<T> items)
		{
			return null;
		}

		IImmutableList<T> IImmutableList<T>.Remove(T value, IEqualityComparer<T> equalityComparer)
		{
			return null;
		}

		IImmutableList<T> IImmutableList<T>.RemoveAll(Predicate<T> match)
		{
			return null;
		}

		IImmutableList<T> IImmutableList<T>.RemoveRange(IEnumerable<T> items, IEqualityComparer<T> equalityComparer)
		{
			return null;
		}

		IImmutableList<T> IImmutableList<T>.RemoveRange(int index, int count)
		{
			return null;
		}

		IImmutableList<T> IImmutableList<T>.RemoveAt(int index)
		{
			return null;
		}

		IImmutableList<T> IImmutableList<T>.SetItem(int index, T value)
		{
			return null;
		}

		IImmutableList<T> IImmutableList<T>.Replace(T oldValue, T newValue, IEqualityComparer<T> equalityComparer)
		{
			return null;
		}

		int IList.Add(object value)
		{
			return 0;
		}

		void IList.Clear()
		{
		}

		bool IList.Contains(object value)
		{
			return false;
		}

		int IList.IndexOf(object value)
		{
			return 0;
		}

		void IList.Insert(int index, object value)
		{
		}

		void IList.Remove(object value)
		{
		}

		void IList.RemoveAt(int index)
		{
		}

		void ICollection.CopyTo(Array array, int index)
		{
		}

		bool IStructuralEquatable.Equals(object other, IEqualityComparer comparer)
		{
			return false;
		}

		int IStructuralEquatable.GetHashCode(IEqualityComparer comparer)
		{
			return 0;
		}

		int IStructuralComparable.CompareTo(object other, IComparer comparer)
		{
			return 0;
		}

		private System.Collections.Immutable.ImmutableArray<T> RemoveAtRange(ICollection<int> indicesToRemove)
		{
			return default(System.Collections.Immutable.ImmutableArray<T>);
		}

		internal ImmutableArray([Nullable(new byte[] { 2, 1 })] T[] items)
		{
			array = null;
		}

		[System.Runtime.Versioning.NonVersionable]
		public static bool operator ==([Nullable(new byte[] { 0, 1 })] System.Collections.Immutable.ImmutableArray<T> left, [Nullable(new byte[] { 0, 1 })] System.Collections.Immutable.ImmutableArray<T> right)
		{
			return false;
		}

		[System.Runtime.Versioning.NonVersionable]
		public static bool operator !=([Nullable(new byte[] { 0, 1 })] System.Collections.Immutable.ImmutableArray<T> left, [Nullable(new byte[] { 0, 1 })] System.Collections.Immutable.ImmutableArray<T> right)
		{
			return false;
		}

		public static bool operator ==([Nullable(new byte[] { 0, 1 })] System.Collections.Immutable.ImmutableArray<T>? left, [Nullable(new byte[] { 0, 1 })] System.Collections.Immutable.ImmutableArray<T>? right)
		{
			return false;
		}

		public static bool operator !=([Nullable(new byte[] { 0, 1 })] System.Collections.Immutable.ImmutableArray<T>? left, [Nullable(new byte[] { 0, 1 })] System.Collections.Immutable.ImmutableArray<T>? right)
		{
			return false;
		}

		public ref T ItemRef(int index)
		{
			throw null;
		}

		public void CopyTo(T[] destination)
		{
		}

		public void CopyTo(T[] destination, int destinationIndex)
		{
		}

		public void CopyTo(int sourceIndex, T[] destination, int destinationIndex, int length)
		{
		}

		public Builder ToBuilder()
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(0)]
		public Enumerator GetEnumerator()
		{
			return default(Enumerator);
		}

		public override int GetHashCode()
		{
			return 0;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		[System.Runtime.Versioning.NonVersionable]
		public bool Equals([Nullable(new byte[] { 0, 1 })] System.Collections.Immutable.ImmutableArray<T> other)
		{
			return false;
		}

		[NullableContext(0)]
		public static System.Collections.Immutable.ImmutableArray<T> CastUp<TDerived>([Nullable(new byte[] { 0, 1 })] System.Collections.Immutable.ImmutableArray<TDerived> items) where TDerived : class, T
		{
			return default(System.Collections.Immutable.ImmutableArray<T>);
		}

		[NullableContext(0)]
		public System.Collections.Immutable.ImmutableArray<TOther> CastArray<TOther>() where TOther : class
		{
			return default(System.Collections.Immutable.ImmutableArray<TOther>);
		}

		[NullableContext(0)]
		public System.Collections.Immutable.ImmutableArray<TOther> As<TOther>() where TOther : class
		{
			return default(System.Collections.Immutable.ImmutableArray<TOther>);
		}

		IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		internal void ThrowNullRefIfNotInitialized()
		{
		}

		private void ThrowInvalidOperationIfNotInitialized()
		{
		}
	}
}
