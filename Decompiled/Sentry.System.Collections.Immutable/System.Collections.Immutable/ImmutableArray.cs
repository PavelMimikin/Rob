using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.Versioning;

namespace System.Collections.Immutable;

internal static class ImmutableArray
{
	internal static readonly byte[] TwoElementArray;

	public static ImmutableArray<T?> Create<T>()
	{
		return default;
	}

	public static ImmutableArray<T> Create<T>(T item) where T : notnull
	{
		return default;
	}

	public static ImmutableArray<T> Create<T>(T item1, T item2) where T : notnull
	{
		return default;
	}

	public static ImmutableArray<T> Create<T>(T item1, T item2, T item3) where T : notnull
	{
		return default;
	}

	public static ImmutableArray<T> Create<T>(T item1, T item2, T item3, T item4) where T : notnull
	{
		return default;
	}

	public static ImmutableArray<T> CreateRange<T>(IEnumerable<T> items) where T : notnull
	{
		return default;
	}

	public static ImmutableArray<T?> Create<T>(params T[]? items)
	{
		return default;
	}

	public static ImmutableArray<T> Create<T>(T[] items, int start, int length) where T : notnull
	{
		return default;
	}

	public static ImmutableArray<T?> Create<T>(ImmutableArray<T> items, int start, int length)
	{
		return default;
	}

	public static ImmutableArray<TResult?> CreateRange<TSource, TResult>(ImmutableArray<TSource> items, Func<TSource, TResult> selector)
	{
		return default;
	}

	public static ImmutableArray<TResult?> CreateRange<TSource, TResult>(ImmutableArray<TSource> items, int start, int length, Func<TSource, TResult> selector)
	{
		return default;
	}

	public static ImmutableArray<TResult?> CreateRange<TSource, TArg, TResult>(ImmutableArray<TSource> items, Func<TSource, TArg, TResult> selector, TArg arg)
	{
		return default;
	}

	public static ImmutableArray<TResult?> CreateRange<TSource, TArg, TResult>(ImmutableArray<TSource> items, int start, int length, Func<TSource, TArg, TResult> selector, TArg arg)
	{
		return default;
	}

	public static ImmutableArray<T>.Builder CreateBuilder<T>() where T : notnull
	{
		return null;
	}

	public static ImmutableArray<T>.Builder CreateBuilder<T>(int initialCapacity) where T : notnull
	{
		return null;
	}

	public static ImmutableArray<TSource> ToImmutableArray<TSource>(this IEnumerable<TSource> items) where TSource : notnull
	{
		return default;
	}

	public static ImmutableArray<TSource> ToImmutableArray<TSource>(this ImmutableArray<TSource>.Builder builder) where TSource : notnull
	{
		return default;
	}

	public static int BinarySearch<T>(this ImmutableArray<T> array, T value) where T : notnull
	{
		return 0;
	}

	public static int BinarySearch<T>(this ImmutableArray<T> array, T value, IComparer<T>? comparer) where T : notnull
	{
		return 0;
	}

	public static int BinarySearch<T>(this ImmutableArray<T> array, int index, int length, T value) where T : notnull
	{
		return 0;
	}

	public static int BinarySearch<T>(this ImmutableArray<T> array, int index, int length, T value, IComparer<T>? comparer) where T : notnull
	{
		return 0;
	}
}
[DebuggerDisplay("{DebuggerDisplay,nq}")]
[NonVersionable]
internal struct ImmutableArray<T> : IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T>, IList<T>, ICollection<T>, IEquatable<ImmutableArray<T>>, IList, ICollection, IImmutableArray, IStructuralComparable, IStructuralEquatable, IImmutableList<T> where T : notnull
{
	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(ImmutableArrayBuilderDebuggerProxy<>))]
	public sealed class Builder : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IReadOnlyList<T>, IReadOnlyCollection<T>
	{
		[CompilerGenerated]
		private sealed class _003CGetEnumerator_003Ed__50 : IEnumerator<T>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private T _003C_003E2__current;

			public ImmutableArray<T>.Builder _003C_003E4__this;

			private int _003Ci_003E5__2;

			T IEnumerator<T>.Current
			{
				[DebuggerHidden]
				get
				{
					return default;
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
				return default;
			}
			set
			{
			}
		}

		bool ICollection<T>.IsReadOnly => false;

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

		public ImmutableArray<T> ToImmutable()
		{
			return default;
		}

		public ImmutableArray<T> MoveToImmutable()
		{
			return default;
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

		public void AddRange<TDerived>(TDerived[] items) where TDerived : notnull, T
		{
		}

		public void AddRange(T[] items, int length)
		{
		}

		public void AddRange(ImmutableArray<T> items)
		{
		}

		public void AddRange(ImmutableArray<T> items, int length)
		{
		}

		public void AddRange<TDerived>(ImmutableArray<TDerived> items) where TDerived : T
		{
		}

		public void AddRange(Builder items)
		{
		}

		public void AddRange<TDerived>(ImmutableArray<TDerived>.Builder items) where TDerived : notnull, T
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

		public int IndexOf(T item, int startIndex, int count, IEqualityComparer<T>? equalityComparer)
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

		public int LastIndexOf(T item, int startIndex, int count, IEqualityComparer<T>? equalityComparer)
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

		public void Sort(IComparer<T>? comparer)
		{
		}

		public void Sort(int index, int count, IComparer<T>? comparer)
		{
		}

		[IteratorStateMachine(typeof(ImmutableArray<>.Builder._003CGetEnumerator_003Ed__50))]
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

		private void AddRange<TDerived>(TDerived[] items, int length) where TDerived : notnull, T
		{
		}
	}

	public struct Enumerator
	{
		private readonly T[] _array = null;

		private int _index = 0;

		public T Current => default;

		internal Enumerator(T[] array)
		{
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

		public T Current => default;

		object IEnumerator.Current => null;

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

	public static readonly ImmutableArray<T> Empty;

	[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
	internal T[]? array = null;

	T IList<T>.this[int index]
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	bool ICollection<T>.IsReadOnly => false;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	int ICollection<T>.Count => 0;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	int IReadOnlyCollection<T>.Count => 0;

	T IReadOnlyList<T>.this[int index] => default;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	bool IList.IsFixedSize => false;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	bool IList.IsReadOnly => false;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	int ICollection.Count => 0;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	bool ICollection.IsSynchronized => false;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	object ICollection.SyncRoot => null;

	object? IList.this[int index]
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
		[NonVersionable]
		get
		{
			return default;
		}
	}

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	public bool IsEmpty
	{
		[NonVersionable]
		get
		{
			return false;
		}
	}

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	public int Length
	{
		[NonVersionable]
		get
		{
			return 0;
		}
	}

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	public bool IsDefault => false;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	public bool IsDefaultOrEmpty => false;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	Array? IImmutableArray.Array => null;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string DebuggerDisplay => null;

	public ReadOnlySpan<T> AsSpan()
	{
		return default;
	}

	public ReadOnlyMemory<T> AsMemory()
	{
		return default;
	}

	public int IndexOf(T item)
	{
		return 0;
	}

	public int IndexOf(T item, int startIndex, IEqualityComparer<T>? equalityComparer)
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

	public int IndexOf(T item, int startIndex, int count, IEqualityComparer<T>? equalityComparer)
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

	public int LastIndexOf(T item, int startIndex, int count, IEqualityComparer<T>? equalityComparer)
	{
		return 0;
	}

	public bool Contains(T item)
	{
		return false;
	}

	public ImmutableArray<T> Insert(int index, T item)
	{
		return default;
	}

	public ImmutableArray<T> InsertRange(int index, IEnumerable<T> items)
	{
		return default;
	}

	public ImmutableArray<T> InsertRange(int index, ImmutableArray<T> items)
	{
		return default;
	}

	public ImmutableArray<T> Add(T item)
	{
		return default;
	}

	public ImmutableArray<T> AddRange(IEnumerable<T> items)
	{
		return default;
	}

	public ImmutableArray<T> AddRange(ImmutableArray<T> items)
	{
		return default;
	}

	public ImmutableArray<T> SetItem(int index, T item)
	{
		return default;
	}

	public ImmutableArray<T> Replace(T oldValue, T newValue)
	{
		return default;
	}

	public ImmutableArray<T> Replace(T oldValue, T newValue, IEqualityComparer<T>? equalityComparer)
	{
		return default;
	}

	public ImmutableArray<T> Remove(T item)
	{
		return default;
	}

	public ImmutableArray<T> Remove(T item, IEqualityComparer<T>? equalityComparer)
	{
		return default;
	}

	public ImmutableArray<T> RemoveAt(int index)
	{
		return default;
	}

	public ImmutableArray<T> RemoveRange(int index, int length)
	{
		return default;
	}

	public ImmutableArray<T> RemoveRange(IEnumerable<T> items)
	{
		return default;
	}

	public ImmutableArray<T> RemoveRange(IEnumerable<T> items, IEqualityComparer<T>? equalityComparer)
	{
		return default;
	}

	public ImmutableArray<T> RemoveRange(ImmutableArray<T> items)
	{
		return default;
	}

	public ImmutableArray<T> RemoveRange(ImmutableArray<T> items, IEqualityComparer<T>? equalityComparer)
	{
		return default;
	}

	public ImmutableArray<T> RemoveAll(Predicate<T> match)
	{
		return default;
	}

	public ImmutableArray<T> Clear()
	{
		return default;
	}

	public ImmutableArray<T> Sort()
	{
		return default;
	}

	public ImmutableArray<T> Sort(Comparison<T> comparison)
	{
		return default;
	}

	public ImmutableArray<T> Sort(IComparer<T>? comparer)
	{
		return default;
	}

	public ImmutableArray<T> Sort(int index, int count, IComparer<T>? comparer)
	{
		return default;
	}

	public IEnumerable<TResult> OfType<TResult>() where TResult : notnull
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

	private ImmutableArray<T> RemoveAtRange(ICollection<int> indicesToRemove)
	{
		return default;
	}

	internal ImmutableArray(T[]? items)
	{
	}

	[NonVersionable]
	public static bool operator ==(ImmutableArray<T> left, ImmutableArray<T> right)
	{
		return false;
	}

	[NonVersionable]
	public static bool operator !=(ImmutableArray<T> left, ImmutableArray<T> right)
	{
		return false;
	}

	public static bool operator ==(ImmutableArray<T>? left, ImmutableArray<T>? right)
	{
		return false;
	}

	public static bool operator !=(ImmutableArray<T>? left, ImmutableArray<T>? right)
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

	public ImmutableArray<T>.Builder ToBuilder()
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Enumerator GetEnumerator()
	{
		return default;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	[NonVersionable]
	public bool Equals(ImmutableArray<T> other)
	{
		return false;
	}

	public static ImmutableArray<T> CastUp<TDerived>(ImmutableArray<TDerived> items) where TDerived : class, T
	{
		return default;
	}

	public ImmutableArray<TOther> CastArray<TOther>() where TOther : class
	{
		return default;
	}

	public ImmutableArray<TOther> As<TOther>() where TOther : class
	{
		return default;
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
