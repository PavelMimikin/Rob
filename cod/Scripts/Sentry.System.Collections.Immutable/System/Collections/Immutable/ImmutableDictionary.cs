using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Collections.Immutable
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class ImmutableDictionary
	{
		public static ImmutableDictionary<TKey, TValue> Create<TKey, TValue>()
		{
			return null;
		}

		public static ImmutableDictionary<TKey, TValue> Create<TKey, TValue>([Nullable(new byte[] { 2, 1 })] IEqualityComparer<TKey> keyComparer)
		{
			return null;
		}

		public static ImmutableDictionary<TKey, TValue> Create<TKey, TValue>([Nullable(new byte[] { 2, 1 })] IEqualityComparer<TKey> keyComparer, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<TValue> valueComparer)
		{
			return null;
		}

		public static ImmutableDictionary<TKey, TValue> CreateRange<TKey, TValue>([Nullable(new byte[] { 1, 0, 1, 1 })] IEnumerable<KeyValuePair<TKey, TValue>> items)
		{
			return null;
		}

		public static ImmutableDictionary<TKey, TValue> CreateRange<TKey, TValue>([Nullable(new byte[] { 2, 1 })] IEqualityComparer<TKey> keyComparer, [Nullable(new byte[] { 1, 0, 1, 1 })] IEnumerable<KeyValuePair<TKey, TValue>> items)
		{
			return null;
		}

		public static ImmutableDictionary<TKey, TValue> CreateRange<TKey, TValue>([Nullable(new byte[] { 2, 1 })] IEqualityComparer<TKey> keyComparer, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<TValue> valueComparer, [Nullable(new byte[] { 1, 0, 1, 1 })] IEnumerable<KeyValuePair<TKey, TValue>> items)
		{
			return null;
		}

		public static ImmutableDictionary<TKey, TValue>.Builder CreateBuilder<TKey, TValue>()
		{
			return null;
		}

		public static ImmutableDictionary<TKey, TValue>.Builder CreateBuilder<TKey, TValue>([Nullable(new byte[] { 2, 1 })] IEqualityComparer<TKey> keyComparer)
		{
			return null;
		}

		public static ImmutableDictionary<TKey, TValue>.Builder CreateBuilder<TKey, TValue>([Nullable(new byte[] { 2, 1 })] IEqualityComparer<TKey> keyComparer, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<TValue> valueComparer)
		{
			return null;
		}

		public static ImmutableDictionary<TKey, TValue> ToImmutableDictionary<TSource, TKey, TValue>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TValue> elementSelector, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<TKey> keyComparer, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<TValue> valueComparer)
		{
			return null;
		}

		public static ImmutableDictionary<TKey, TValue> ToImmutableDictionary<TKey, TValue>(this ImmutableDictionary<TKey, TValue>.Builder builder)
		{
			return null;
		}

		public static ImmutableDictionary<TKey, TValue> ToImmutableDictionary<TSource, TKey, TValue>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TValue> elementSelector, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<TKey> keyComparer)
		{
			return null;
		}

		public static ImmutableDictionary<TKey, TSource> ToImmutableDictionary<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
		{
			return null;
		}

		public static ImmutableDictionary<TKey, TSource> ToImmutableDictionary<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<TKey> keyComparer)
		{
			return null;
		}

		public static ImmutableDictionary<TKey, TValue> ToImmutableDictionary<TSource, TKey, TValue>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TValue> elementSelector)
		{
			return null;
		}

		public static ImmutableDictionary<TKey, TValue> ToImmutableDictionary<TKey, TValue>([Nullable(new byte[] { 1, 0, 1, 1 })] this IEnumerable<KeyValuePair<TKey, TValue>> source, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<TKey> keyComparer, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<TValue> valueComparer)
		{
			return null;
		}

		public static ImmutableDictionary<TKey, TValue> ToImmutableDictionary<TKey, TValue>([Nullable(new byte[] { 1, 0, 1, 1 })] this IEnumerable<KeyValuePair<TKey, TValue>> source, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<TKey> keyComparer)
		{
			return null;
		}

		public static ImmutableDictionary<TKey, TValue> ToImmutableDictionary<TKey, TValue>([Nullable(new byte[] { 1, 0, 1, 1 })] this IEnumerable<KeyValuePair<TKey, TValue>> source)
		{
			return null;
		}

		public static bool Contains<TKey, TValue>(this IImmutableDictionary<TKey, TValue> map, TKey key, TValue value)
		{
			return false;
		}

		public static TValue GetValueOrDefault<TKey, TValue>(this IImmutableDictionary<TKey, TValue> dictionary, TKey key)
		{
			return default(TValue);
		}

		public static TValue GetValueOrDefault<TKey, TValue>(this IImmutableDictionary<TKey, TValue> dictionary, TKey key, TValue defaultValue)
		{
			return default(TValue);
		}
	}
	[NullableContext(1)]
	[Nullable(0)]
	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(ImmutableDictionaryDebuggerProxy<, >))]
	internal sealed class ImmutableDictionary<TKey, TValue> : IImmutableDictionary<TKey, TValue>, IReadOnlyDictionary<TKey, TValue>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IReadOnlyCollection<KeyValuePair<TKey, TValue>>, IImmutableDictionaryInternal<TKey, TValue>, IHashKeyCollection<TKey>, IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IDictionary, ICollection
	{
		[Nullable(0)]
		[DebuggerDisplay("Count = {Count}")]
		[DebuggerTypeProxy(typeof(ImmutableDictionaryBuilderDebuggerProxy<, >))]
		public sealed class Builder : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IReadOnlyDictionary<TKey, TValue>, IReadOnlyCollection<KeyValuePair<TKey, TValue>>, IDictionary, ICollection
		{
			[CompilerGenerated]
			private sealed class _003Cget_Keys_003Ed__18 : IEnumerable<TKey>, IEnumerable, IEnumerator<TKey>, IEnumerator, IDisposable
			{
				private int _003C_003E1__state;

				private TKey _003C_003E2__current;

				private int _003C_003El__initialThreadId;

				public Builder _003C_003E4__this;

				private Enumerator _003C_003E7__wrap1;

				TKey IEnumerator<TKey>.Current
				{
					[DebuggerHidden]
					get
					{
						return default(TKey);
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
				public _003Cget_Keys_003Ed__18(int _003C_003E1__state)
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

				private void _003C_003Em__Finally1()
				{
				}

				[DebuggerHidden]
				void IEnumerator.Reset()
				{
				}

				[DebuggerHidden]
				IEnumerator<TKey> IEnumerable<TKey>.GetEnumerator()
				{
					return null;
				}

				[DebuggerHidden]
				IEnumerator IEnumerable.GetEnumerator()
				{
					return null;
				}
			}

			[CompilerGenerated]
			private sealed class _003Cget_Values_003Ed__22 : IEnumerable<TValue>, IEnumerable, IEnumerator<TValue>, IEnumerator, IDisposable
			{
				private int _003C_003E1__state;

				private TValue _003C_003E2__current;

				private int _003C_003El__initialThreadId;

				public Builder _003C_003E4__this;

				private Enumerator _003C_003E7__wrap1;

				TValue IEnumerator<TValue>.Current
				{
					[DebuggerHidden]
					get
					{
						return default(TValue);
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
				public _003Cget_Values_003Ed__22(int _003C_003E1__state)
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

				private void _003C_003Em__Finally1()
				{
				}

				[DebuggerHidden]
				void IEnumerator.Reset()
				{
				}

				[DebuggerHidden]
				IEnumerator<TValue> IEnumerable<TValue>.GetEnumerator()
				{
					return null;
				}

				[DebuggerHidden]
				IEnumerator IEnumerable.GetEnumerator()
				{
					return null;
				}
			}

			private SortedInt32KeyNode<HashBucket> _root;

			private Comparers _comparers;

			private int _count;

			private ImmutableDictionary<TKey, TValue> _immutable;

			private int _version;

			private object _syncRoot;

			public IEqualityComparer<TKey> KeyComparer
			{
				get
				{
					return null;
				}
				set
				{
				}
			}

			public IEqualityComparer<TValue> ValueComparer
			{
				get
				{
					return null;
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

			bool ICollection<KeyValuePair<TKey, TValue>>.IsReadOnly
			{
				get
				{
					return false;
				}
			}

			public IEnumerable<TKey> Keys
			{
				[IteratorStateMachine(typeof(ImmutableDictionary<, >.Builder._003Cget_Keys_003Ed__18))]
				get
				{
					return null;
				}
			}

			ICollection<TKey> IDictionary<TKey, TValue>.Keys
			{
				get
				{
					return null;
				}
			}

			public IEnumerable<TValue> Values
			{
				[IteratorStateMachine(typeof(ImmutableDictionary<, >.Builder._003Cget_Values_003Ed__22))]
				get
				{
					return null;
				}
			}

			ICollection<TValue> IDictionary<TKey, TValue>.Values
			{
				get
				{
					return null;
				}
			}

			bool IDictionary.IsFixedSize
			{
				get
				{
					return false;
				}
			}

			bool IDictionary.IsReadOnly
			{
				get
				{
					return false;
				}
			}

			ICollection IDictionary.Keys
			{
				get
				{
					return null;
				}
			}

			ICollection IDictionary.Values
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

			[Nullable(2)]
			object IDictionary.this[object key]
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

			[Nullable(new byte[] { 1, 0, 0, 0 })]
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

			public TValue this[TKey key]
			{
				get
				{
					return default(TValue);
				}
				set
				{
				}
			}

			internal Builder(ImmutableDictionary<TKey, TValue> map)
			{
			}

			void IDictionary.Add(object key, object value)
			{
			}

			bool IDictionary.Contains(object key)
			{
				return false;
			}

			IDictionaryEnumerator IDictionary.GetEnumerator()
			{
				return null;
			}

			void IDictionary.Remove(object key)
			{
			}

			void ICollection.CopyTo(Array array, int arrayIndex)
			{
			}

			public void AddRange([Nullable(new byte[] { 1, 0, 1, 1 })] IEnumerable<KeyValuePair<TKey, TValue>> items)
			{
			}

			public void RemoveRange(IEnumerable<TKey> keys)
			{
			}

			[NullableContext(0)]
			public Enumerator GetEnumerator()
			{
				return default(Enumerator);
			}

			public TValue GetValueOrDefault(TKey key)
			{
				return default(TValue);
			}

			public TValue GetValueOrDefault(TKey key, TValue defaultValue)
			{
				return default(TValue);
			}

			public ImmutableDictionary<TKey, TValue> ToImmutable()
			{
				return null;
			}

			public void Add(TKey key, TValue value)
			{
			}

			public bool ContainsKey(TKey key)
			{
				return false;
			}

			public bool ContainsValue(TValue value)
			{
				return false;
			}

			public bool Remove(TKey key)
			{
				return false;
			}

			public bool TryGetValue(TKey key, [MaybeNullWhen(false)] out TValue value)
			{
				value = default(TValue);
				return false;
			}

			public bool TryGetKey(TKey equalKey, out TKey actualKey)
			{
				actualKey = default(TKey);
				return false;
			}

			public void Add([Nullable(new byte[] { 0, 1, 1 })] KeyValuePair<TKey, TValue> item)
			{
			}

			public void Clear()
			{
			}

			public bool Contains([Nullable(new byte[] { 0, 1, 1 })] KeyValuePair<TKey, TValue> item)
			{
				return false;
			}

			void ICollection<KeyValuePair<TKey, TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
			{
			}

			public bool Remove([Nullable(new byte[] { 0, 1, 1 })] KeyValuePair<TKey, TValue> item)
			{
				return false;
			}

			IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<TKey, TValue>>.GetEnumerator()
			{
				return null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}

			private bool Apply(MutationResult result)
			{
				return false;
			}
		}

		[Nullable(0)]
		internal sealed class Comparers : IEqualityComparer<HashBucket>, IEqualityComparer<KeyValuePair<TKey, TValue>>
		{
			[Nullable(new byte[] { 1, 0, 0 })]
			internal static readonly Comparers Default;

			private readonly IEqualityComparer<TKey> _keyComparer;

			private readonly IEqualityComparer<TValue> _valueComparer;

			internal IEqualityComparer<TKey> KeyComparer
			{
				get
				{
					return null;
				}
			}

			[Nullable(new byte[] { 1, 0, 1, 1 })]
			internal IEqualityComparer<KeyValuePair<TKey, TValue>> KeyOnlyComparer
			{
				get
				{
					return null;
				}
			}

			internal IEqualityComparer<TValue> ValueComparer
			{
				get
				{
					return null;
				}
			}

			[Nullable(new byte[] { 1, 0, 0, 0 })]
			internal IEqualityComparer<HashBucket> HashBucketEqualityComparer
			{
				get
				{
					return null;
				}
			}

			internal Comparers(IEqualityComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer)
			{
			}

			[NullableContext(0)]
			public bool Equals(HashBucket x, HashBucket y)
			{
				return false;
			}

			[NullableContext(0)]
			public int GetHashCode(HashBucket obj)
			{
				return 0;
			}

			bool IEqualityComparer<KeyValuePair<TKey, TValue>>.Equals(KeyValuePair<TKey, TValue> x, KeyValuePair<TKey, TValue> y)
			{
				return false;
			}

			int IEqualityComparer<KeyValuePair<TKey, TValue>>.GetHashCode(KeyValuePair<TKey, TValue> obj)
			{
				return 0;
			}

			internal static Comparers Get(IEqualityComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer)
			{
				return null;
			}

			internal Comparers WithValueComparer(IEqualityComparer<TValue> valueComparer)
			{
				return null;
			}
		}

		[NullableContext(0)]
		public struct Enumerator : IEnumerator<KeyValuePair<TKey, TValue>>, IEnumerator, IDisposable
		{
			private readonly Builder _builder;

			private SortedInt32KeyNode<HashBucket>.Enumerator _mapEnumerator;

			private HashBucket.Enumerator _bucketEnumerator;

			private int _enumeratingBuilderVersion;

			[Nullable(new byte[] { 0, 1, 1 })]
			public KeyValuePair<TKey, TValue> Current
			{
				get
				{
					return default(KeyValuePair<TKey, TValue>);
				}
			}

			[Nullable(1)]
			object IEnumerator.Current
			{
				get
				{
					return null;
				}
			}

			internal Enumerator([Nullable(new byte[] { 1, 0, 0, 0 })] SortedInt32KeyNode<HashBucket> root, [Nullable(new byte[] { 2, 0, 0 })] Builder builder = null)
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
		[IsReadOnly]
		internal struct HashBucket : IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
		{
			internal struct Enumerator : IEnumerator<KeyValuePair<TKey, TValue>>, IEnumerator, IDisposable
			{
				private enum Position
				{
					BeforeFirst = 0,
					First = 1,
					Additional = 2,
					End = 3
				}

				private readonly HashBucket _bucket;

				private Position _currentPosition;

				private ImmutableList<KeyValuePair<TKey, TValue>>.Enumerator _additionalEnumerator;

				[Nullable(1)]
				object IEnumerator.Current
				{
					get
					{
						return null;
					}
				}

				[Nullable(new byte[] { 0, 1, 1 })]
				public KeyValuePair<TKey, TValue> Current
				{
					get
					{
						return default(KeyValuePair<TKey, TValue>);
					}
				}

				internal Enumerator(HashBucket bucket)
				{
					_bucket = default(HashBucket);
					_currentPosition = default(Position);
					_additionalEnumerator = default(ImmutableList<KeyValuePair<TKey, TValue>>.Enumerator);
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

			private readonly KeyValuePair<TKey, TValue> _firstValue;

			private readonly ImmutableList<KeyValuePair<TKey, TValue>>.Node _additionalElements;

			internal bool IsEmpty
			{
				get
				{
					return false;
				}
			}

			[Nullable(new byte[] { 0, 1, 1 })]
			internal KeyValuePair<TKey, TValue> FirstValue
			{
				get
				{
					return default(KeyValuePair<TKey, TValue>);
				}
			}

			[Nullable(new byte[] { 1, 0, 1, 1 })]
			internal ImmutableList<KeyValuePair<TKey, TValue>>.Node AdditionalElements
			{
				get
				{
					return null;
				}
			}

			private HashBucket(KeyValuePair<TKey, TValue> firstElement, ImmutableList<KeyValuePair<TKey, TValue>>.Node additionalElements = null)
			{
				_firstValue = default(KeyValuePair<TKey, TValue>);
				_additionalElements = null;
			}

			public Enumerator GetEnumerator()
			{
				return default(Enumerator);
			}

			IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<TKey, TValue>>.GetEnumerator()
			{
				return null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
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

			internal HashBucket Add([Nullable(1)] TKey key, [Nullable(1)] TValue value, [Nullable(new byte[] { 1, 0, 1, 1 })] IEqualityComparer<KeyValuePair<TKey, TValue>> keyOnlyComparer, [Nullable(1)] IEqualityComparer<TValue> valueComparer, KeyCollisionBehavior behavior, out OperationResult result)
			{
				result = default(OperationResult);
				return default(HashBucket);
			}

			internal HashBucket Remove([Nullable(1)] TKey key, [Nullable(new byte[] { 1, 0, 1, 1 })] IEqualityComparer<KeyValuePair<TKey, TValue>> keyOnlyComparer, out OperationResult result)
			{
				result = default(OperationResult);
				return default(HashBucket);
			}

			[NullableContext(1)]
			internal bool TryGetValue(TKey key, [Nullable(new byte[] { 1, 0, 0 })] Comparers comparers, [MaybeNullWhen(false)] out TValue value)
			{
				value = default(TValue);
				return false;
			}

			[NullableContext(1)]
			internal bool TryGetKey(TKey equalKey, [Nullable(new byte[] { 1, 0, 0 })] Comparers comparers, out TKey actualKey)
			{
				actualKey = default(TKey);
				return false;
			}

			internal void Freeze()
			{
			}
		}

		[IsReadOnly]
		private struct MutationInput
		{
			private readonly SortedInt32KeyNode<HashBucket> _root;

			private readonly Comparers _comparers;

			internal SortedInt32KeyNode<HashBucket> Root
			{
				get
				{
					return null;
				}
			}

			internal Comparers Comparers
			{
				get
				{
					return null;
				}
			}

			internal IEqualityComparer<TKey> KeyComparer
			{
				get
				{
					return null;
				}
			}

			internal IEqualityComparer<KeyValuePair<TKey, TValue>> KeyOnlyComparer
			{
				get
				{
					return null;
				}
			}

			internal IEqualityComparer<TValue> ValueComparer
			{
				get
				{
					return null;
				}
			}

			internal IEqualityComparer<HashBucket> HashBucketComparer
			{
				get
				{
					return null;
				}
			}

			internal MutationInput(SortedInt32KeyNode<HashBucket> root, Comparers comparers)
			{
				_root = null;
				_comparers = null;
			}

			internal MutationInput(ImmutableDictionary<TKey, TValue> map)
			{
				_root = null;
				_comparers = null;
			}
		}

		[IsReadOnly]
		private struct MutationResult
		{
			private readonly SortedInt32KeyNode<HashBucket> _root;

			private readonly int _countAdjustment;

			internal SortedInt32KeyNode<HashBucket> Root
			{
				get
				{
					return null;
				}
			}

			internal int CountAdjustment
			{
				get
				{
					return 0;
				}
			}

			internal MutationResult(MutationInput unchangedInput)
			{
				_root = null;
				_countAdjustment = 0;
			}

			internal MutationResult(SortedInt32KeyNode<HashBucket> root, int countAdjustment)
			{
				_root = null;
				_countAdjustment = 0;
			}

			internal ImmutableDictionary<TKey, TValue> Finalize(ImmutableDictionary<TKey, TValue> priorMap)
			{
				return null;
			}
		}

		[NullableContext(0)]
		internal enum KeyCollisionBehavior
		{
			SetValue = 0,
			Skip = 1,
			ThrowIfValueDifferent = 2,
			ThrowAlways = 3
		}

		[NullableContext(0)]
		internal enum OperationResult
		{
			AppliedWithoutSizeChange = 0,
			SizeChanged = 1,
			NoChangeRequired = 2
		}

		[CompilerGenerated]
		private sealed class _003Cget_Keys_003Ed__25 : IEnumerable<TKey>, IEnumerable, IEnumerator<TKey>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private TKey _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			public ImmutableDictionary<TKey, TValue> _003C_003E4__this;

			private SortedInt32KeyNode<HashBucket>.Enumerator _003C_003E7__wrap1;

			private HashBucket.Enumerator _003C_003E7__wrap2;

			TKey IEnumerator<TKey>.Current
			{
				[DebuggerHidden]
				get
				{
					return default(TKey);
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
			public _003Cget_Keys_003Ed__25(int _003C_003E1__state)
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

			private void _003C_003Em__Finally1()
			{
			}

			private void _003C_003Em__Finally2()
			{
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			[DebuggerHidden]
			IEnumerator<TKey> IEnumerable<TKey>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		[CompilerGenerated]
		private sealed class _003Cget_Values_003Ed__27 : IEnumerable<TValue>, IEnumerable, IEnumerator<TValue>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private TValue _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			public ImmutableDictionary<TKey, TValue> _003C_003E4__this;

			private SortedInt32KeyNode<HashBucket>.Enumerator _003C_003E7__wrap1;

			private HashBucket.Enumerator _003C_003E7__wrap2;

			TValue IEnumerator<TValue>.Current
			{
				[DebuggerHidden]
				get
				{
					return default(TValue);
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
			public _003Cget_Values_003Ed__27(int _003C_003E1__state)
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

			private void _003C_003Em__Finally1()
			{
			}

			private void _003C_003Em__Finally2()
			{
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			[DebuggerHidden]
			IEnumerator<TValue> IEnumerable<TValue>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		public static readonly ImmutableDictionary<TKey, TValue> Empty;

		private static readonly Action<KeyValuePair<int, HashBucket>> s_FreezeBucketAction;

		private readonly int _count;

		private readonly SortedInt32KeyNode<HashBucket> _root;

		private readonly Comparers _comparers;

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

		public IEqualityComparer<TKey> KeyComparer
		{
			get
			{
				return null;
			}
		}

		public IEqualityComparer<TValue> ValueComparer
		{
			get
			{
				return null;
			}
		}

		public IEnumerable<TKey> Keys
		{
			[IteratorStateMachine(typeof(ImmutableDictionary<, >._003Cget_Keys_003Ed__25))]
			get
			{
				return null;
			}
		}

		public IEnumerable<TValue> Values
		{
			[IteratorStateMachine(typeof(ImmutableDictionary<, >._003Cget_Values_003Ed__27))]
			get
			{
				return null;
			}
		}

		ICollection<TKey> IDictionary<TKey, TValue>.Keys
		{
			get
			{
				return null;
			}
		}

		ICollection<TValue> IDictionary<TKey, TValue>.Values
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

		public TValue this[TKey key]
		{
			get
			{
				return default(TValue);
			}
		}

		TValue IDictionary<TKey, TValue>.this[TKey key]
		{
			get
			{
				return default(TValue);
			}
			set
			{
			}
		}

		bool ICollection<KeyValuePair<TKey, TValue>>.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		bool IDictionary.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		bool IDictionary.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		ICollection IDictionary.Keys
		{
			get
			{
				return null;
			}
		}

		ICollection IDictionary.Values
		{
			get
			{
				return null;
			}
		}

		[Nullable(new byte[] { 1, 0, 0, 0 })]
		internal SortedInt32KeyNode<HashBucket> Root
		{
			get
			{
				return null;
			}
		}

		[Nullable(2)]
		object IDictionary.this[object key]
		{
			get
			{
				return null;
			}
			set
			{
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

		private ImmutableDictionary(SortedInt32KeyNode<HashBucket> root, Comparers comparers, int count)
		{
		}

		private ImmutableDictionary(Comparers comparers = null)
		{
		}

		public ImmutableDictionary<TKey, TValue> Clear()
		{
			return null;
		}

		IImmutableDictionary<TKey, TValue> IImmutableDictionary<TKey, TValue>.Clear()
		{
			return null;
		}

		public Builder ToBuilder()
		{
			return null;
		}

		public ImmutableDictionary<TKey, TValue> Add(TKey key, TValue value)
		{
			return null;
		}

		public ImmutableDictionary<TKey, TValue> AddRange([Nullable(new byte[] { 1, 0, 1, 1 })] IEnumerable<KeyValuePair<TKey, TValue>> pairs)
		{
			return null;
		}

		public ImmutableDictionary<TKey, TValue> SetItem(TKey key, TValue value)
		{
			return null;
		}

		public ImmutableDictionary<TKey, TValue> SetItems([Nullable(new byte[] { 1, 0, 1, 1 })] IEnumerable<KeyValuePair<TKey, TValue>> items)
		{
			return null;
		}

		public ImmutableDictionary<TKey, TValue> Remove(TKey key)
		{
			return null;
		}

		public ImmutableDictionary<TKey, TValue> RemoveRange(IEnumerable<TKey> keys)
		{
			return null;
		}

		public bool ContainsKey(TKey key)
		{
			return false;
		}

		public bool Contains([Nullable(new byte[] { 0, 1, 1 })] KeyValuePair<TKey, TValue> pair)
		{
			return false;
		}

		public bool TryGetValue(TKey key, [MaybeNullWhen(false)] out TValue value)
		{
			value = default(TValue);
			return false;
		}

		public bool TryGetKey(TKey equalKey, out TKey actualKey)
		{
			actualKey = default(TKey);
			return false;
		}

		public ImmutableDictionary<TKey, TValue> WithComparers([Nullable(new byte[] { 2, 1 })] IEqualityComparer<TKey> keyComparer, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<TValue> valueComparer)
		{
			return null;
		}

		public ImmutableDictionary<TKey, TValue> WithComparers([Nullable(new byte[] { 2, 1 })] IEqualityComparer<TKey> keyComparer)
		{
			return null;
		}

		public bool ContainsValue(TValue value)
		{
			return false;
		}

		[NullableContext(0)]
		public Enumerator GetEnumerator()
		{
			return default(Enumerator);
		}

		IImmutableDictionary<TKey, TValue> IImmutableDictionary<TKey, TValue>.Add(TKey key, TValue value)
		{
			return null;
		}

		IImmutableDictionary<TKey, TValue> IImmutableDictionary<TKey, TValue>.SetItem(TKey key, TValue value)
		{
			return null;
		}

		IImmutableDictionary<TKey, TValue> IImmutableDictionary<TKey, TValue>.SetItems(IEnumerable<KeyValuePair<TKey, TValue>> items)
		{
			return null;
		}

		IImmutableDictionary<TKey, TValue> IImmutableDictionary<TKey, TValue>.AddRange(IEnumerable<KeyValuePair<TKey, TValue>> pairs)
		{
			return null;
		}

		IImmutableDictionary<TKey, TValue> IImmutableDictionary<TKey, TValue>.RemoveRange(IEnumerable<TKey> keys)
		{
			return null;
		}

		IImmutableDictionary<TKey, TValue> IImmutableDictionary<TKey, TValue>.Remove(TKey key)
		{
			return null;
		}

		void IDictionary<TKey, TValue>.Add(TKey key, TValue value)
		{
		}

		bool IDictionary<TKey, TValue>.Remove(TKey key)
		{
			return false;
		}

		void ICollection<KeyValuePair<TKey, TValue>>.Add(KeyValuePair<TKey, TValue> item)
		{
		}

		void ICollection<KeyValuePair<TKey, TValue>>.Clear()
		{
		}

		bool ICollection<KeyValuePair<TKey, TValue>>.Remove(KeyValuePair<TKey, TValue> item)
		{
			return false;
		}

		void ICollection<KeyValuePair<TKey, TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
		{
		}

		void IDictionary.Add(object key, object value)
		{
		}

		bool IDictionary.Contains(object key)
		{
			return false;
		}

		IDictionaryEnumerator IDictionary.GetEnumerator()
		{
			return null;
		}

		void IDictionary.Remove(object key)
		{
		}

		void IDictionary.Clear()
		{
		}

		void ICollection.CopyTo(Array array, int arrayIndex)
		{
		}

		IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<TKey, TValue>>.GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		private static ImmutableDictionary<TKey, TValue> EmptyWithComparers(Comparers comparers)
		{
			return null;
		}

		private static bool TryCastToImmutableMap(IEnumerable<KeyValuePair<TKey, TValue>> sequence, [NotNullWhen(true)] out ImmutableDictionary<TKey, TValue> other)
		{
			other = null;
			return false;
		}

		private static bool ContainsKey(TKey key, MutationInput origin)
		{
			return false;
		}

		private static bool Contains(KeyValuePair<TKey, TValue> keyValuePair, MutationInput origin)
		{
			return false;
		}

		private static bool TryGetValue(TKey key, MutationInput origin, [MaybeNullWhen(false)] out TValue value)
		{
			value = default(TValue);
			return false;
		}

		private static bool TryGetKey(TKey equalKey, MutationInput origin, out TKey actualKey)
		{
			actualKey = default(TKey);
			return false;
		}

		private static MutationResult Add(TKey key, TValue value, KeyCollisionBehavior behavior, MutationInput origin)
		{
			return default(MutationResult);
		}

		private static MutationResult AddRange(IEnumerable<KeyValuePair<TKey, TValue>> items, MutationInput origin, KeyCollisionBehavior collisionBehavior = KeyCollisionBehavior.ThrowIfValueDifferent)
		{
			return default(MutationResult);
		}

		private static MutationResult Remove(TKey key, MutationInput origin)
		{
			return default(MutationResult);
		}

		private static SortedInt32KeyNode<HashBucket> UpdateRoot(SortedInt32KeyNode<HashBucket> root, int hashCode, HashBucket newBucket, IEqualityComparer<HashBucket> hashBucketComparer)
		{
			return null;
		}

		private static ImmutableDictionary<TKey, TValue> Wrap(SortedInt32KeyNode<HashBucket> root, Comparers comparers, int count)
		{
			return null;
		}

		private ImmutableDictionary<TKey, TValue> Wrap(SortedInt32KeyNode<HashBucket> root, int adjustedCountIfDifferentRoot)
		{
			return null;
		}

		private ImmutableDictionary<TKey, TValue> AddRange(IEnumerable<KeyValuePair<TKey, TValue>> pairs, bool avoidToHashMap)
		{
			return null;
		}
	}
}
