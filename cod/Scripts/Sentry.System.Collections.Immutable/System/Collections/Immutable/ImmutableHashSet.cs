using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Collections.Immutable
{
	[NullableContext(1)]
	[Nullable(0)]
	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(ImmutableEnumerableDebuggerProxy<>))]
	internal sealed class ImmutableHashSet<T> : IImmutableSet<T>, IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable, IHashKeyCollection<T>, ICollection<T>, ISet<T>, ICollection, IStrongEnumerable<T, ImmutableHashSet<T>.Enumerator>
	{
		private class HashBucketByValueEqualityComparer : IEqualityComparer<HashBucket>
		{
			private static readonly IEqualityComparer<HashBucket> s_defaultInstance;

			private readonly IEqualityComparer<T> _valueComparer;

			internal static IEqualityComparer<HashBucket> DefaultInstance
			{
				get
				{
					return null;
				}
			}

			internal HashBucketByValueEqualityComparer(IEqualityComparer<T> valueComparer)
			{
			}

			public bool Equals(HashBucket x, HashBucket y)
			{
				return false;
			}

			public int GetHashCode(HashBucket obj)
			{
				return 0;
			}
		}

		private class HashBucketByRefEqualityComparer : IEqualityComparer<HashBucket>
		{
			private static readonly IEqualityComparer<HashBucket> s_defaultInstance;

			internal static IEqualityComparer<HashBucket> DefaultInstance
			{
				get
				{
					return null;
				}
			}

			private HashBucketByRefEqualityComparer()
			{
			}

			public bool Equals(HashBucket x, HashBucket y)
			{
				return false;
			}

			public int GetHashCode(HashBucket obj)
			{
				return 0;
			}
		}

		[Nullable(0)]
		[DebuggerDisplay("Count = {Count}")]
		public sealed class Builder : IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable, ISet<T>, ICollection<T>
		{
			private SortedInt32KeyNode<HashBucket> _root;

			private IEqualityComparer<T> _equalityComparer;

			private readonly IEqualityComparer<HashBucket> _hashBucketEqualityComparer;

			private int _count;

			private ImmutableHashSet<T> _immutable;

			private int _version;

			public int Count
			{
				get
				{
					return 0;
				}
			}

			bool ICollection<T>.IsReadOnly
			{
				get
				{
					return false;
				}
			}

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

			internal int Version
			{
				get
				{
					return 0;
				}
			}

			[Nullable(0)]
			private MutationInput Origin
			{
				get
				{
					return default(MutationInput);
				}
			}

			[Nullable(new byte[] { 1, 0, 0 })]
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

			[NullableContext(0)]
			public Enumerator GetEnumerator()
			{
				return default(Enumerator);
			}

			public ImmutableHashSet<T> ToImmutable()
			{
				return null;
			}

			public bool TryGetValue(T equalValue, out T actualValue)
			{
				actualValue = default(T);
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

			private void Apply(MutationResult result)
			{
			}
		}

		[NullableContext(0)]
		public struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable, IStrongEnumerator<T>
		{
			private readonly Builder _builder;

			private SortedInt32KeyNode<HashBucket>.Enumerator _mapEnumerator;

			private HashBucket.Enumerator _bucketEnumerator;

			private int _enumeratingBuilderVersion;

			[Nullable(1)]
			public T Current
			{
				[NullableContext(1)]
				get
				{
					return default(T);
				}
			}

			[Nullable(2)]
			object IEnumerator.Current
			{
				get
				{
					return null;
				}
			}

			internal Enumerator([Nullable(new byte[] { 1, 0, 0 })] SortedInt32KeyNode<HashBucket> root, [Nullable(new byte[] { 2, 0 })] Builder builder = null)
			{
				_builder = null;
				_mapEnumerator = default(SortedInt32KeyNode<HashBucket>.Enumerator);
				_bucketEnumerator = default(HashBucket.Enumerator);
				_enumeratingBuilderVersion = 0;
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

		[NullableContext(0)]
		internal enum OperationResult
		{
			SizeChanged = 0,
			NoChangeRequired = 1
		}

		[NullableContext(0)]
		[IsReadOnly]
		internal struct HashBucket
		{
			internal struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable
			{
				private enum Position
				{
					BeforeFirst = 0,
					First = 1,
					Additional = 2,
					End = 3
				}

				private readonly HashBucket _bucket;

				private bool _disposed;

				private Position _currentPosition;

				private ImmutableList<T>.Enumerator _additionalEnumerator;

				[Nullable(2)]
				object IEnumerator.Current
				{
					get
					{
						return null;
					}
				}

				[Nullable(1)]
				public T Current
				{
					[NullableContext(1)]
					get
					{
						return default(T);
					}
				}

				internal Enumerator(HashBucket bucket)
				{
					_bucket = default(HashBucket);
					_disposed = false;
					_currentPosition = default(Position);
					_additionalEnumerator = default(ImmutableList<T>.Enumerator);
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

			private readonly T _firstValue;

			private readonly ImmutableList<T>.Node _additionalElements;

			internal bool IsEmpty
			{
				get
				{
					return false;
				}
			}

			private HashBucket(T firstElement, ImmutableList<T>.Node additionalElements = null)
			{
				_firstValue = default(T);
				_additionalElements = null;
			}

			public Enumerator GetEnumerator()
			{
				return default(Enumerator);
			}

			[NullableContext(2)]
			public override bool Equals(object obj)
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

			internal bool EqualsByValue(HashBucket other, [Nullable(1)] IEqualityComparer<T> valueComparer)
			{
				return false;
			}

			internal HashBucket Add([Nullable(1)] T value, [Nullable(1)] IEqualityComparer<T> valueComparer, out OperationResult result)
			{
				result = default(OperationResult);
				return default(HashBucket);
			}

			[NullableContext(1)]
			internal bool Contains(T value, IEqualityComparer<T> valueComparer)
			{
				return false;
			}

			[NullableContext(1)]
			internal bool TryExchange(T value, IEqualityComparer<T> valueComparer, out T existingValue)
			{
				existingValue = default(T);
				return false;
			}

			internal HashBucket Remove([Nullable(1)] T value, [Nullable(1)] IEqualityComparer<T> equalityComparer, out OperationResult result)
			{
				result = default(OperationResult);
				return default(HashBucket);
			}

			internal void Freeze()
			{
			}
		}

		[IsReadOnly]
		private struct MutationInput
		{
			private readonly SortedInt32KeyNode<HashBucket> _root;

			private readonly IEqualityComparer<T> _equalityComparer;

			private readonly int _count;

			private readonly IEqualityComparer<HashBucket> _hashBucketEqualityComparer;

			internal SortedInt32KeyNode<HashBucket> Root
			{
				get
				{
					return null;
				}
			}

			internal IEqualityComparer<T> EqualityComparer
			{
				get
				{
					return null;
				}
			}

			internal int Count
			{
				get
				{
					return 0;
				}
			}

			internal IEqualityComparer<HashBucket> HashBucketEqualityComparer
			{
				get
				{
					return null;
				}
			}

			internal MutationInput(ImmutableHashSet<T> set)
			{
				_root = null;
				_equalityComparer = null;
				_count = 0;
				_hashBucketEqualityComparer = null;
			}

			internal MutationInput(SortedInt32KeyNode<HashBucket> root, IEqualityComparer<T> equalityComparer, IEqualityComparer<HashBucket> hashBucketEqualityComparer, int count)
			{
				_root = null;
				_equalityComparer = null;
				_count = 0;
				_hashBucketEqualityComparer = null;
			}
		}

		private enum CountType
		{
			Adjustment = 0,
			FinalValue = 1
		}

		[IsReadOnly]
		private struct MutationResult
		{
			private readonly SortedInt32KeyNode<HashBucket> _root;

			private readonly int _count;

			private readonly CountType _countType;

			internal SortedInt32KeyNode<HashBucket> Root
			{
				get
				{
					return null;
				}
			}

			internal int Count
			{
				get
				{
					return 0;
				}
			}

			internal CountType CountType
			{
				get
				{
					return default(CountType);
				}
			}

			internal MutationResult(SortedInt32KeyNode<HashBucket> root, int count, CountType countType = CountType.Adjustment)
			{
				_root = null;
				_count = 0;
				_countType = default(CountType);
			}

			internal ImmutableHashSet<T> Finalize(ImmutableHashSet<T> priorSet)
			{
				return null;
			}
		}

		[IsReadOnly]
		private struct NodeEnumerable : IEnumerable<T>, IEnumerable
		{
			private readonly SortedInt32KeyNode<HashBucket> _root;

			internal NodeEnumerable(SortedInt32KeyNode<HashBucket> root)
			{
				_root = null;
			}

			public Enumerator GetEnumerator()
			{
				return default(Enumerator);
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

		private static readonly Action<KeyValuePair<int, HashBucket>> s_FreezeBucketAction;

		private readonly IEqualityComparer<T> _equalityComparer;

		private readonly int _count;

		private readonly SortedInt32KeyNode<HashBucket> _root;

		private readonly IEqualityComparer<HashBucket> _hashBucketEqualityComparer;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public bool IsEmpty
		{
			get
			{
				return false;
			}
		}

		public IEqualityComparer<T> KeyComparer
		{
			get
			{
				return null;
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

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		internal IBinaryTree Root
		{
			get
			{
				return null;
			}
		}

		[Nullable(0)]
		private MutationInput Origin
		{
			get
			{
				return default(MutationInput);
			}
		}

		bool ICollection<T>.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		internal ImmutableHashSet(IEqualityComparer<T> equalityComparer)
		{
		}

		private ImmutableHashSet(SortedInt32KeyNode<HashBucket> root, IEqualityComparer<T> equalityComparer, int count)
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

		public Builder ToBuilder()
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
			actualValue = default(T);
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

		public ImmutableHashSet<T> WithComparer([Nullable(new byte[] { 2, 1 })] IEqualityComparer<T> equalityComparer)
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

		[NullableContext(0)]
		public Enumerator GetEnumerator()
		{
			return default(Enumerator);
		}

		IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		private static bool IsSupersetOf(IEnumerable<T> other, MutationInput origin)
		{
			return false;
		}

		private static MutationResult Add(T item, MutationInput origin)
		{
			return default(MutationResult);
		}

		private static MutationResult Remove(T item, MutationInput origin)
		{
			return default(MutationResult);
		}

		private static bool Contains(T item, MutationInput origin)
		{
			return false;
		}

		private static MutationResult Union(IEnumerable<T> other, MutationInput origin)
		{
			return default(MutationResult);
		}

		private static bool Overlaps(IEnumerable<T> other, MutationInput origin)
		{
			return false;
		}

		private static bool SetEquals(IEnumerable<T> other, MutationInput origin)
		{
			return false;
		}

		private static SortedInt32KeyNode<HashBucket> UpdateRoot(SortedInt32KeyNode<HashBucket> root, int hashCode, IEqualityComparer<HashBucket> hashBucketEqualityComparer, HashBucket newBucket)
		{
			return null;
		}

		private static MutationResult Intersect(IEnumerable<T> other, MutationInput origin)
		{
			return default(MutationResult);
		}

		private static MutationResult Except(IEnumerable<T> other, IEqualityComparer<T> equalityComparer, IEqualityComparer<HashBucket> hashBucketEqualityComparer, SortedInt32KeyNode<HashBucket> root)
		{
			return default(MutationResult);
		}

		private static MutationResult SymmetricExcept(IEnumerable<T> other, MutationInput origin)
		{
			return default(MutationResult);
		}

		private static bool IsProperSubsetOf(IEnumerable<T> other, MutationInput origin)
		{
			return false;
		}

		private static bool IsProperSupersetOf(IEnumerable<T> other, MutationInput origin)
		{
			return false;
		}

		private static bool IsSubsetOf(IEnumerable<T> other, MutationInput origin)
		{
			return false;
		}

		private static ImmutableHashSet<T> Wrap(SortedInt32KeyNode<HashBucket> root, IEqualityComparer<T> equalityComparer, int count)
		{
			return null;
		}

		private static IEqualityComparer<HashBucket> GetHashBucketEqualityComparer(IEqualityComparer<T> valueComparer)
		{
			return null;
		}

		private ImmutableHashSet<T> Wrap(SortedInt32KeyNode<HashBucket> root, int adjustedCountIfDifferentRoot)
		{
			return null;
		}

		private ImmutableHashSet<T> Union(IEnumerable<T> items, bool avoidWithComparer)
		{
			return null;
		}
	}
	[NullableContext(1)]
	[Nullable(0)]
	internal static class ImmutableHashSet
	{
		public static ImmutableHashSet<T> Create<T>()
		{
			return null;
		}

		public static ImmutableHashSet<T> Create<T>([Nullable(new byte[] { 2, 1 })] IEqualityComparer<T> equalityComparer)
		{
			return null;
		}

		public static ImmutableHashSet<T> Create<T>(T item)
		{
			return null;
		}

		public static ImmutableHashSet<T> Create<T>([Nullable(new byte[] { 2, 1 })] IEqualityComparer<T> equalityComparer, T item)
		{
			return null;
		}

		public static ImmutableHashSet<T> CreateRange<T>(IEnumerable<T> items)
		{
			return null;
		}

		public static ImmutableHashSet<T> CreateRange<T>([Nullable(new byte[] { 2, 1 })] IEqualityComparer<T> equalityComparer, IEnumerable<T> items)
		{
			return null;
		}

		public static ImmutableHashSet<T> Create<T>(params T[] items)
		{
			return null;
		}

		public static ImmutableHashSet<T> Create<T>([Nullable(new byte[] { 2, 1 })] IEqualityComparer<T> equalityComparer, params T[] items)
		{
			return null;
		}

		public static ImmutableHashSet<T>.Builder CreateBuilder<T>()
		{
			return null;
		}

		public static ImmutableHashSet<T>.Builder CreateBuilder<T>([Nullable(new byte[] { 2, 1 })] IEqualityComparer<T> equalityComparer)
		{
			return null;
		}

		public static ImmutableHashSet<TSource> ToImmutableHashSet<TSource>(this IEnumerable<TSource> source, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<TSource> equalityComparer)
		{
			return null;
		}

		public static ImmutableHashSet<TSource> ToImmutableHashSet<TSource>(this ImmutableHashSet<TSource>.Builder builder)
		{
			return null;
		}

		public static ImmutableHashSet<TSource> ToImmutableHashSet<TSource>(this IEnumerable<TSource> source)
		{
			return null;
		}
	}
}
