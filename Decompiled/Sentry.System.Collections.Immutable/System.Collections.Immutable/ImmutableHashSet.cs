using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace System.Collections.Immutable;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(ImmutableEnumerableDebuggerProxy<>))]
internal sealed class ImmutableHashSet<T> : IImmutableSet<T>, IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable, IHashKeyCollection<T>, ICollection<T>, ISet<T>, ICollection, IStrongEnumerable<T, ImmutableHashSet<T>.Enumerator> where T : notnull
{
	private class HashBucketByValueEqualityComparer : IEqualityComparer<HashBucket>
	{
		private static readonly IEqualityComparer<ImmutableHashSet<T>.HashBucket> s_defaultInstance;

		private readonly IEqualityComparer<T> _valueComparer;

		internal static IEqualityComparer<ImmutableHashSet<T>.HashBucket> DefaultInstance => null;

		internal HashBucketByValueEqualityComparer(IEqualityComparer<T> valueComparer)
		{
		}

		public bool Equals(ImmutableHashSet<T>.HashBucket x, ImmutableHashSet<T>.HashBucket y)
		{
			return false;
		}

		public int GetHashCode(ImmutableHashSet<T>.HashBucket obj)
		{
			return 0;
		}
	}

	private class HashBucketByRefEqualityComparer : IEqualityComparer<HashBucket>
	{
		private static readonly IEqualityComparer<ImmutableHashSet<T>.HashBucket> s_defaultInstance;

		internal static IEqualityComparer<ImmutableHashSet<T>.HashBucket> DefaultInstance => null;

		private HashBucketByRefEqualityComparer()
		{
		}

		public bool Equals(ImmutableHashSet<T>.HashBucket x, ImmutableHashSet<T>.HashBucket y)
		{
			return false;
		}

		public int GetHashCode(ImmutableHashSet<T>.HashBucket obj)
		{
			return 0;
		}
	}

	[DebuggerDisplay("Count = {Count}")]
	public sealed class Builder : IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable, ISet<T>, ICollection<T>
	{
		private SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket> _root;

		private IEqualityComparer<T> _equalityComparer;

		private readonly IEqualityComparer<ImmutableHashSet<T>.HashBucket> _hashBucketEqualityComparer;

		private int _count;

		private ImmutableHashSet<T> _immutable;

		private int _version;

		public int Count => 0;

		bool ICollection<T>.IsReadOnly => false;

		public IEqualityComparer<T> KeyComparer
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		internal int Version => 0;

		private MutationInput Origin => default;

		private SortedInt32KeyNode<HashBucket> Root
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		internal Builder(ImmutableHashSet<T> set)
		{
		}

		public Enumerator GetEnumerator()
		{
			return default;
		}

		public ImmutableHashSet<T> ToImmutable()
		{
			return null;
		}

		public bool TryGetValue(T equalValue, out T actualValue)
		{
			actualValue = default;
			return false;
		}

		public bool Add(T item)
		{
			return false;
		}

		public bool Remove(T item)
		{
			return false;
		}

		public bool Contains(T item)
		{
			return false;
		}

		public void Clear()
		{
		}

		public void ExceptWith(IEnumerable<T> other)
		{
		}

		public void IntersectWith(IEnumerable<T> other)
		{
		}

		public bool IsProperSubsetOf(IEnumerable<T> other)
		{
			return false;
		}

		public bool IsProperSupersetOf(IEnumerable<T> other)
		{
			return false;
		}

		public bool IsSubsetOf(IEnumerable<T> other)
		{
			return false;
		}

		public bool IsSupersetOf(IEnumerable<T> other)
		{
			return false;
		}

		public bool Overlaps(IEnumerable<T> other)
		{
			return false;
		}

		public bool SetEquals(IEnumerable<T> other)
		{
			return false;
		}

		public void SymmetricExceptWith(IEnumerable<T> other)
		{
		}

		public void UnionWith(IEnumerable<T> other)
		{
		}

		void ICollection<T>.Add(T item)
		{
		}

		void ICollection<T>.CopyTo(T[] array, int arrayIndex)
		{
		}

		IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		private void Apply(ImmutableHashSet<T>.MutationResult result)
		{
		}
	}

	public struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable, IStrongEnumerator<T>
	{
		private readonly Builder _builder = null;

		private SortedInt32KeyNode<HashBucket>.Enumerator _mapEnumerator = default;

		private HashBucket.Enumerator _bucketEnumerator = default;

		private int _enumeratingBuilderVersion = 0;

		public T Current => default;

		object? IEnumerator.Current => null;

		internal Enumerator(SortedInt32KeyNode<HashBucket> root, Builder? builder = null)
		{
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

		private void ThrowIfChanged()
		{
		}
	}

	internal enum OperationResult
	{
		SizeChanged,
		NoChangeRequired
	}

	internal readonly struct HashBucket
	{
		internal struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable
		{
			private enum Position
			{
				BeforeFirst,
				First,
				Additional,
				End
			}

			private readonly HashBucket _bucket = default;

			private bool _disposed = false;

			private Position _currentPosition = default;

			private ImmutableList<T>.Enumerator _additionalEnumerator = default;

			object? IEnumerator.Current => null;

			public T Current => default;

			internal Enumerator(HashBucket bucket)
			{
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

			private void ThrowIfDisposed()
			{
			}
		}

		private readonly T _firstValue = default;

		private readonly ImmutableList<T>.Node _additionalElements = null;

		internal bool IsEmpty => false;

		private HashBucket(T firstElement, ImmutableList<T>.Node additionalElements = null)
		{
		}

		public Enumerator GetEnumerator()
		{
			return default;
		}

		public override bool Equals(object? obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		internal bool EqualsByRef(HashBucket other)
		{
			return false;
		}

		internal bool EqualsByValue(HashBucket other, IEqualityComparer<T> valueComparer)
		{
			return false;
		}

		internal HashBucket Add(T value, IEqualityComparer<T> valueComparer, out OperationResult result)
		{
			result = default;
			return default;
		}

		internal bool Contains(T value, IEqualityComparer<T> valueComparer)
		{
			return false;
		}

		internal bool TryExchange(T value, IEqualityComparer<T> valueComparer, out T existingValue)
		{
			existingValue = default;
			return false;
		}

		internal HashBucket Remove(T value, IEqualityComparer<T> equalityComparer, out OperationResult result)
		{
			result = default;
			return default;
		}

		internal void Freeze()
		{
		}
	}

	private readonly struct MutationInput
	{
		private readonly SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket> _root = null;

		private readonly IEqualityComparer<T> _equalityComparer = null;

		private readonly int _count = 0;

		private readonly IEqualityComparer<ImmutableHashSet<T>.HashBucket> _hashBucketEqualityComparer = null;

		internal SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket> Root => null;

		internal IEqualityComparer<T> EqualityComparer => null;

		internal int Count => 0;

		internal IEqualityComparer<ImmutableHashSet<T>.HashBucket> HashBucketEqualityComparer => null;

		internal MutationInput(ImmutableHashSet<T> set)
		{
		}

		internal MutationInput(SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket> root, IEqualityComparer<T> equalityComparer, IEqualityComparer<ImmutableHashSet<T>.HashBucket> hashBucketEqualityComparer, int count)
		{
		}
	}

	private enum CountType
	{
		Adjustment,
		FinalValue
	}

	private readonly struct MutationResult
	{
		private readonly SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket> _root = null;

		private readonly int _count = 0;

		private readonly ImmutableHashSet<T>.CountType _countType = default;

		internal SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket> Root => null;

		internal int Count => 0;

		internal ImmutableHashSet<T>.CountType CountType => default;

		internal MutationResult(SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket> root, int count, ImmutableHashSet<T>.CountType countType = ImmutableHashSet<T>.CountType.Adjustment)
		{
		}

		internal ImmutableHashSet<T> Finalize(ImmutableHashSet<T> priorSet)
		{
			return null;
		}
	}

	private readonly struct NodeEnumerable : IEnumerable<T>, IEnumerable
	{
		private readonly SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket> _root = null;

		internal NodeEnumerable(SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket> root)
		{
		}

		public ImmutableHashSet<T>.Enumerator GetEnumerator()
		{
			return default;
		}

		[ExcludeFromCodeCoverage]
		IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			return null;
		}

		[ExcludeFromCodeCoverage]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	public static readonly ImmutableHashSet<T> Empty;

	private static readonly Action<KeyValuePair<int, ImmutableHashSet<T>.HashBucket>> s_FreezeBucketAction;

	private readonly IEqualityComparer<T> _equalityComparer;

	private readonly int _count;

	private readonly SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket> _root;

	private readonly IEqualityComparer<ImmutableHashSet<T>.HashBucket> _hashBucketEqualityComparer;

	public int Count => 0;

	public bool IsEmpty => false;

	public IEqualityComparer<T> KeyComparer => null;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	object ICollection.SyncRoot => null;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	bool ICollection.IsSynchronized => false;

	internal IBinaryTree Root => null;

	private MutationInput Origin => default;

	bool ICollection<T>.IsReadOnly => false;

	internal ImmutableHashSet(IEqualityComparer<T> equalityComparer)
	{
	}

	private ImmutableHashSet(SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket> root, IEqualityComparer<T> equalityComparer, int count)
	{
	}

	public ImmutableHashSet<T> Clear()
	{
		return null;
	}

	IImmutableSet<T> IImmutableSet<T>.Clear()
	{
		return null;
	}

	public ImmutableHashSet<T>.Builder ToBuilder()
	{
		return null;
	}

	public ImmutableHashSet<T> Add(T item)
	{
		return null;
	}

	public ImmutableHashSet<T> Remove(T item)
	{
		return null;
	}

	public bool TryGetValue(T equalValue, out T actualValue)
	{
		actualValue = default;
		return false;
	}

	public ImmutableHashSet<T> Union(IEnumerable<T> other)
	{
		return null;
	}

	public ImmutableHashSet<T> Intersect(IEnumerable<T> other)
	{
		return null;
	}

	public ImmutableHashSet<T> Except(IEnumerable<T> other)
	{
		return null;
	}

	public ImmutableHashSet<T> SymmetricExcept(IEnumerable<T> other)
	{
		return null;
	}

	public bool SetEquals(IEnumerable<T> other)
	{
		return false;
	}

	public bool IsProperSubsetOf(IEnumerable<T> other)
	{
		return false;
	}

	public bool IsProperSupersetOf(IEnumerable<T> other)
	{
		return false;
	}

	public bool IsSubsetOf(IEnumerable<T> other)
	{
		return false;
	}

	public bool IsSupersetOf(IEnumerable<T> other)
	{
		return false;
	}

	public bool Overlaps(IEnumerable<T> other)
	{
		return false;
	}

	IImmutableSet<T> IImmutableSet<T>.Add(T item)
	{
		return null;
	}

	IImmutableSet<T> IImmutableSet<T>.Remove(T item)
	{
		return null;
	}

	IImmutableSet<T> IImmutableSet<T>.Union(IEnumerable<T> other)
	{
		return null;
	}

	IImmutableSet<T> IImmutableSet<T>.Intersect(IEnumerable<T> other)
	{
		return null;
	}

	IImmutableSet<T> IImmutableSet<T>.Except(IEnumerable<T> other)
	{
		return null;
	}

	IImmutableSet<T> IImmutableSet<T>.SymmetricExcept(IEnumerable<T> other)
	{
		return null;
	}

	public bool Contains(T item)
	{
		return false;
	}

	public ImmutableHashSet<T> WithComparer(IEqualityComparer<T>? equalityComparer)
	{
		return null;
	}

	bool ISet<T>.Add(T item)
	{
		return false;
	}

	void ISet<T>.ExceptWith(IEnumerable<T> other)
	{
	}

	void ISet<T>.IntersectWith(IEnumerable<T> other)
	{
	}

	void ISet<T>.SymmetricExceptWith(IEnumerable<T> other)
	{
	}

	void ISet<T>.UnionWith(IEnumerable<T> other)
	{
	}

	void ICollection<T>.CopyTo(T[] array, int arrayIndex)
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

	void ICollection.CopyTo(Array array, int arrayIndex)
	{
	}

	public Enumerator GetEnumerator()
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

	private static bool IsSupersetOf(IEnumerable<T> other, ImmutableHashSet<T>.MutationInput origin)
	{
		return false;
	}

	private static ImmutableHashSet<T>.MutationResult Add(T item, ImmutableHashSet<T>.MutationInput origin)
	{
		return default;
	}

	private static ImmutableHashSet<T>.MutationResult Remove(T item, ImmutableHashSet<T>.MutationInput origin)
	{
		return default;
	}

	private static bool Contains(T item, ImmutableHashSet<T>.MutationInput origin)
	{
		return false;
	}

	private static ImmutableHashSet<T>.MutationResult Union(IEnumerable<T> other, ImmutableHashSet<T>.MutationInput origin)
	{
		return default;
	}

	private static bool Overlaps(IEnumerable<T> other, ImmutableHashSet<T>.MutationInput origin)
	{
		return false;
	}

	private static bool SetEquals(IEnumerable<T> other, ImmutableHashSet<T>.MutationInput origin)
	{
		return false;
	}

	private static SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket> UpdateRoot(SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket> root, int hashCode, IEqualityComparer<ImmutableHashSet<T>.HashBucket> hashBucketEqualityComparer, ImmutableHashSet<T>.HashBucket newBucket)
	{
		return null;
	}

	private static ImmutableHashSet<T>.MutationResult Intersect(IEnumerable<T> other, ImmutableHashSet<T>.MutationInput origin)
	{
		return default;
	}

	private static ImmutableHashSet<T>.MutationResult Except(IEnumerable<T> other, IEqualityComparer<T> equalityComparer, IEqualityComparer<ImmutableHashSet<T>.HashBucket> hashBucketEqualityComparer, SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket> root)
	{
		return default;
	}

	private static ImmutableHashSet<T>.MutationResult SymmetricExcept(IEnumerable<T> other, ImmutableHashSet<T>.MutationInput origin)
	{
		return default;
	}

	private static bool IsProperSubsetOf(IEnumerable<T> other, ImmutableHashSet<T>.MutationInput origin)
	{
		return false;
	}

	private static bool IsProperSupersetOf(IEnumerable<T> other, ImmutableHashSet<T>.MutationInput origin)
	{
		return false;
	}

	private static bool IsSubsetOf(IEnumerable<T> other, ImmutableHashSet<T>.MutationInput origin)
	{
		return false;
	}

	private static ImmutableHashSet<T> Wrap(SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket> root, IEqualityComparer<T> equalityComparer, int count)
	{
		return null;
	}

	private static IEqualityComparer<ImmutableHashSet<T>.HashBucket> GetHashBucketEqualityComparer(IEqualityComparer<T> valueComparer)
	{
		return null;
	}

	private ImmutableHashSet<T> Wrap(SortedInt32KeyNode<ImmutableHashSet<T>.HashBucket> root, int adjustedCountIfDifferentRoot)
	{
		return null;
	}

	private ImmutableHashSet<T> Union(IEnumerable<T> items, bool avoidWithComparer)
	{
		return null;
	}
}
internal static class ImmutableHashSet
{
	public static ImmutableHashSet<T> Create<T>() where T : notnull
	{
		return null;
	}

	public static ImmutableHashSet<T> Create<T>(IEqualityComparer<T>? equalityComparer) where T : notnull
	{
		return null;
	}

	public static ImmutableHashSet<T> Create<T>(T item) where T : notnull
	{
		return null;
	}

	public static ImmutableHashSet<T> Create<T>(IEqualityComparer<T>? equalityComparer, T item) where T : notnull
	{
		return null;
	}

	public static ImmutableHashSet<T> CreateRange<T>(IEnumerable<T> items) where T : notnull
	{
		return null;
	}

	public static ImmutableHashSet<T> CreateRange<T>(IEqualityComparer<T>? equalityComparer, IEnumerable<T> items) where T : notnull
	{
		return null;
	}

	public static ImmutableHashSet<T> Create<T>(params T[] items) where T : notnull
	{
		return null;
	}

	public static ImmutableHashSet<T> Create<T>(IEqualityComparer<T>? equalityComparer, params T[] items) where T : notnull
	{
		return null;
	}

	public static ImmutableHashSet<T>.Builder CreateBuilder<T>() where T : notnull
	{
		return null;
	}

	public static ImmutableHashSet<T>.Builder CreateBuilder<T>(IEqualityComparer<T>? equalityComparer) where T : notnull
	{
		return null;
	}

	public static ImmutableHashSet<TSource> ToImmutableHashSet<TSource>(this IEnumerable<TSource> source, IEqualityComparer<TSource>? equalityComparer) where TSource : notnull
	{
		return null;
	}

	public static ImmutableHashSet<TSource> ToImmutableHashSet<TSource>(this ImmutableHashSet<TSource>.Builder builder) where TSource : notnull
	{
		return null;
	}

	public static ImmutableHashSet<TSource> ToImmutableHashSet<TSource>(this IEnumerable<TSource> source) where TSource : notnull
	{
		return null;
	}
}
