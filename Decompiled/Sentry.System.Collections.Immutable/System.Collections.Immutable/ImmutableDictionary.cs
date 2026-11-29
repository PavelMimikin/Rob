using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Collections.Immutable;

internal static class ImmutableDictionary
{
	public static ImmutableDictionary<TKey, TValue> Create<TKey, TValue>() where TKey : notnull where TValue : notnull
	{
		return null;
	}

	public static ImmutableDictionary<TKey, TValue> Create<TKey, TValue>(IEqualityComparer<TKey>? keyComparer) where TKey : notnull where TValue : notnull
	{
		return null;
	}

	public static ImmutableDictionary<TKey, TValue> Create<TKey, TValue>(IEqualityComparer<TKey>? keyComparer, IEqualityComparer<TValue>? valueComparer) where TKey : notnull where TValue : notnull
	{
		return null;
	}

	public static ImmutableDictionary<TKey, TValue> CreateRange<TKey, TValue>(IEnumerable<KeyValuePair<TKey, TValue>> items) where TKey : notnull where TValue : notnull
	{
		return null;
	}

	public static ImmutableDictionary<TKey, TValue> CreateRange<TKey, TValue>(IEqualityComparer<TKey>? keyComparer, IEnumerable<KeyValuePair<TKey, TValue>> items) where TKey : notnull where TValue : notnull
	{
		return null;
	}

	public static ImmutableDictionary<TKey, TValue> CreateRange<TKey, TValue>(IEqualityComparer<TKey>? keyComparer, IEqualityComparer<TValue>? valueComparer, IEnumerable<KeyValuePair<TKey, TValue>> items) where TKey : notnull where TValue : notnull
	{
		return null;
	}

	public static ImmutableDictionary<TKey, TValue>.Builder CreateBuilder<TKey, TValue>() where TKey : notnull where TValue : notnull
	{
		return null;
	}

	public static ImmutableDictionary<TKey, TValue>.Builder CreateBuilder<TKey, TValue>(IEqualityComparer<TKey>? keyComparer) where TKey : notnull where TValue : notnull
	{
		return null;
	}

	public static ImmutableDictionary<TKey, TValue>.Builder CreateBuilder<TKey, TValue>(IEqualityComparer<TKey>? keyComparer, IEqualityComparer<TValue>? valueComparer) where TKey : notnull where TValue : notnull
	{
		return null;
	}

	public static ImmutableDictionary<TKey, TValue> ToImmutableDictionary<TSource, TKey, TValue>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TValue> elementSelector, IEqualityComparer<TKey>? keyComparer, IEqualityComparer<TValue>? valueComparer) where TSource : notnull where TKey : notnull where TValue : notnull
	{
		return null;
	}

	public static ImmutableDictionary<TKey, TValue> ToImmutableDictionary<TKey, TValue>(this ImmutableDictionary<TKey, TValue>.Builder builder) where TKey : notnull where TValue : notnull
	{
		return null;
	}

	public static ImmutableDictionary<TKey, TValue> ToImmutableDictionary<TSource, TKey, TValue>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TValue> elementSelector, IEqualityComparer<TKey>? keyComparer) where TSource : notnull where TKey : notnull where TValue : notnull
	{
		return null;
	}

	public static ImmutableDictionary<TKey, TSource> ToImmutableDictionary<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector) where TSource : notnull where TKey : notnull
	{
		return null;
	}

	public static ImmutableDictionary<TKey, TSource> ToImmutableDictionary<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, IEqualityComparer<TKey>? keyComparer) where TSource : notnull where TKey : notnull
	{
		return null;
	}

	public static ImmutableDictionary<TKey, TValue> ToImmutableDictionary<TSource, TKey, TValue>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TValue> elementSelector) where TSource : notnull where TKey : notnull where TValue : notnull
	{
		return null;
	}

	public static ImmutableDictionary<TKey, TValue> ToImmutableDictionary<TKey, TValue>(this IEnumerable<KeyValuePair<TKey, TValue>> source, IEqualityComparer<TKey>? keyComparer, IEqualityComparer<TValue>? valueComparer) where TKey : notnull where TValue : notnull
	{
		return null;
	}

	public static ImmutableDictionary<TKey, TValue> ToImmutableDictionary<TKey, TValue>(this IEnumerable<KeyValuePair<TKey, TValue>> source, IEqualityComparer<TKey>? keyComparer) where TKey : notnull where TValue : notnull
	{
		return null;
	}

	public static ImmutableDictionary<TKey, TValue> ToImmutableDictionary<TKey, TValue>(this IEnumerable<KeyValuePair<TKey, TValue>> source) where TKey : notnull where TValue : notnull
	{
		return null;
	}

	public static bool Contains<TKey, TValue>(this IImmutableDictionary<TKey, TValue> map, TKey key, TValue value) where TKey : notnull where TValue : notnull
	{
		return false;
	}

	public static TValue GetValueOrDefault<TKey, TValue>(this IImmutableDictionary<TKey, TValue> dictionary, TKey key) where TKey : notnull where TValue : notnull
	{
		return default;
	}

	public static TValue GetValueOrDefault<TKey, TValue>(this IImmutableDictionary<TKey, TValue> dictionary, TKey key, TValue defaultValue) where TKey : notnull where TValue : notnull
	{
		return default;
	}
}
[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(ImmutableDictionaryDebuggerProxy<, >))]
internal sealed class ImmutableDictionary<TKey, TValue> : IImmutableDictionary<TKey, TValue>, IReadOnlyDictionary<TKey, TValue>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IReadOnlyCollection<KeyValuePair<TKey, TValue>>, IImmutableDictionaryInternal<TKey, TValue>, IHashKeyCollection<TKey>, IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IDictionary, ICollection where TKey : notnull where TValue : notnull
{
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

			public ImmutableDictionary<TKey, TValue>.Builder _003C_003E4__this;

			private ImmutableDictionary<TKey, TValue>.Enumerator _003C_003E7__wrap1;

			TKey IEnumerator<TKey>.Current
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

			public ImmutableDictionary<TKey, TValue>.Builder _003C_003E4__this;

			private ImmutableDictionary<TKey, TValue>.Enumerator _003C_003E7__wrap1;

			TValue IEnumerator<TValue>.Current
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

		private SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket> _root;

		private ImmutableDictionary<TKey, TValue>.Comparers _comparers;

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

		public int Count => 0;

		bool ICollection<KeyValuePair<TKey, TValue>>.IsReadOnly => false;

		public IEnumerable<TKey> Keys
		{
			[IteratorStateMachine(typeof(ImmutableDictionary<, >.Builder._003Cget_Keys_003Ed__18))]
			get
			{
				return null;
			}
		}

		ICollection<TKey> IDictionary<TKey, TValue>.Keys => null;

		public IEnumerable<TValue> Values
		{
			[IteratorStateMachine(typeof(ImmutableDictionary<, >.Builder._003Cget_Values_003Ed__22))]
			get
			{
				return null;
			}
		}

		ICollection<TValue> IDictionary<TKey, TValue>.Values => null;

		bool IDictionary.IsFixedSize => false;

		bool IDictionary.IsReadOnly => false;

		ICollection IDictionary.Keys => null;

		ICollection IDictionary.Values => null;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		object ICollection.SyncRoot => null;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		bool ICollection.IsSynchronized => false;

		object? IDictionary.this[object key]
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

		public TValue this[TKey key]
		{
			get
			{
				return default;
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

		public void AddRange(IEnumerable<KeyValuePair<TKey, TValue>> items)
		{
		}

		public void RemoveRange(IEnumerable<TKey> keys)
		{
		}

		public Enumerator GetEnumerator()
		{
			return default;
		}

		public TValue GetValueOrDefault(TKey key)
		{
			return default;
		}

		public TValue GetValueOrDefault(TKey key, TValue defaultValue)
		{
			return default;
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
			value = default;
			return false;
		}

		public bool TryGetKey(TKey equalKey, out TKey actualKey)
		{
			actualKey = default;
			return false;
		}

		public void Add(KeyValuePair<TKey, TValue> item)
		{
		}

		public void Clear()
		{
		}

		public bool Contains(KeyValuePair<TKey, TValue> item)
		{
			return false;
		}

		void ICollection<KeyValuePair<TKey, TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
		{
		}

		public bool Remove(KeyValuePair<TKey, TValue> item)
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

		private bool Apply(ImmutableDictionary<TKey, TValue>.MutationResult result)
		{
			return false;
		}
	}

	internal sealed class Comparers : IEqualityComparer<HashBucket>, IEqualityComparer<KeyValuePair<TKey, TValue>>
	{
		internal static readonly Comparers Default;

		private readonly IEqualityComparer<TKey> _keyComparer;

		private readonly IEqualityComparer<TValue> _valueComparer;

		internal IEqualityComparer<TKey> KeyComparer => null;

		internal IEqualityComparer<KeyValuePair<TKey, TValue>> KeyOnlyComparer => null;

		internal IEqualityComparer<TValue> ValueComparer => null;

		internal IEqualityComparer<HashBucket> HashBucketEqualityComparer => null;

		internal Comparers(IEqualityComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer)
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

		bool IEqualityComparer<KeyValuePair<TKey, TValue>>.Equals(KeyValuePair<TKey, TValue> x, KeyValuePair<TKey, TValue> y)
		{
			return false;
		}

		int IEqualityComparer<KeyValuePair<TKey, TValue>>.GetHashCode(KeyValuePair<TKey, TValue> obj)
		{
			return 0;
		}

		internal static ImmutableDictionary<TKey, TValue>.Comparers Get(IEqualityComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer)
		{
			return null;
		}

		internal ImmutableDictionary<TKey, TValue>.Comparers WithValueComparer(IEqualityComparer<TValue> valueComparer)
		{
			return null;
		}
	}

	public struct Enumerator : IEnumerator<KeyValuePair<TKey, TValue>>, IEnumerator, IDisposable
	{
		private readonly Builder _builder = null;

		private SortedInt32KeyNode<HashBucket>.Enumerator _mapEnumerator = default;

		private HashBucket.Enumerator _bucketEnumerator = default;

		private int _enumeratingBuilderVersion = 0;

		public KeyValuePair<TKey, TValue> Current => default;

		object IEnumerator.Current => null;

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

	internal readonly struct HashBucket : IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
	{
		internal struct Enumerator : IEnumerator<KeyValuePair<TKey, TValue>>, IEnumerator, IDisposable
		{
			private enum Position
			{
				BeforeFirst,
				First,
				Additional,
				End
			}

			private readonly HashBucket _bucket = default;

			private Position _currentPosition = default;

			private ImmutableList<KeyValuePair<TKey, TValue>>.Enumerator _additionalEnumerator = default;

			object IEnumerator.Current => null;

			public KeyValuePair<TKey, TValue> Current => default;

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
		}

		private readonly KeyValuePair<TKey, TValue> _firstValue = default;

		private readonly ImmutableList<KeyValuePair<TKey, TValue>>.Node _additionalElements = null;

		internal bool IsEmpty => false;

		internal KeyValuePair<TKey, TValue> FirstValue => default;

		internal ImmutableList<KeyValuePair<TKey, TValue>>.Node AdditionalElements => null;

		private HashBucket(KeyValuePair<TKey, TValue> firstElement, ImmutableList<KeyValuePair<TKey, TValue>>.Node additionalElements = null)
		{
		}

		public Enumerator GetEnumerator()
		{
			return default;
		}

		IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<TKey, TValue>>.GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		public override bool Equals(object? obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		internal HashBucket Add(TKey key, TValue value, IEqualityComparer<KeyValuePair<TKey, TValue>> keyOnlyComparer, IEqualityComparer<TValue> valueComparer, KeyCollisionBehavior behavior, out OperationResult result)
		{
			result = default;
			return default;
		}

		internal HashBucket Remove(TKey key, IEqualityComparer<KeyValuePair<TKey, TValue>> keyOnlyComparer, out OperationResult result)
		{
			result = default;
			return default;
		}

		internal bool TryGetValue(TKey key, Comparers comparers, [MaybeNullWhen(false)] out TValue value)
		{
			value = default;
			return false;
		}

		internal bool TryGetKey(TKey equalKey, Comparers comparers, out TKey actualKey)
		{
			actualKey = default;
			return false;
		}

		internal void Freeze()
		{
		}
	}

	private readonly struct MutationInput
	{
		private readonly SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket> _root = null;

		private readonly ImmutableDictionary<TKey, TValue>.Comparers _comparers = null;

		internal SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket> Root => null;

		internal ImmutableDictionary<TKey, TValue>.Comparers Comparers => null;

		internal IEqualityComparer<TKey> KeyComparer => null;

		internal IEqualityComparer<KeyValuePair<TKey, TValue>> KeyOnlyComparer => null;

		internal IEqualityComparer<TValue> ValueComparer => null;

		internal IEqualityComparer<ImmutableDictionary<TKey, TValue>.HashBucket> HashBucketComparer => null;

		internal MutationInput(SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket> root, ImmutableDictionary<TKey, TValue>.Comparers comparers)
		{
		}

		internal MutationInput(ImmutableDictionary<TKey, TValue> map)
		{
		}
	}

	private readonly struct MutationResult
	{
		private readonly SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket> _root = null;

		private readonly int _countAdjustment = 0;

		internal SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket> Root => null;

		internal int CountAdjustment => 0;

		internal MutationResult(ImmutableDictionary<TKey, TValue>.MutationInput unchangedInput)
		{
		}

		internal MutationResult(SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket> root, int countAdjustment)
		{
		}

		internal ImmutableDictionary<TKey, TValue> Finalize(ImmutableDictionary<TKey, TValue> priorMap)
		{
			return null;
		}
	}

	internal enum KeyCollisionBehavior
	{
		SetValue,
		Skip,
		ThrowIfValueDifferent,
		ThrowAlways
	}

	internal enum OperationResult
	{
		AppliedWithoutSizeChange,
		SizeChanged,
		NoChangeRequired
	}

	[CompilerGenerated]
	private sealed class _003Cget_Keys_003Ed__25 : IEnumerable<TKey>, IEnumerable, IEnumerator<TKey>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private TKey _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public ImmutableDictionary<TKey, TValue> _003C_003E4__this;

		private SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket>.Enumerator _003C_003E7__wrap1;

		private ImmutableDictionary<TKey, TValue>.HashBucket.Enumerator _003C_003E7__wrap2;

		TKey IEnumerator<TKey>.Current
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

		private SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket>.Enumerator _003C_003E7__wrap1;

		private ImmutableDictionary<TKey, TValue>.HashBucket.Enumerator _003C_003E7__wrap2;

		TValue IEnumerator<TValue>.Current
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

	private static readonly Action<KeyValuePair<int, ImmutableDictionary<TKey, TValue>.HashBucket>> s_FreezeBucketAction;

	private readonly int _count;

	private readonly SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket> _root;

	private readonly ImmutableDictionary<TKey, TValue>.Comparers _comparers;

	public int Count => 0;

	public bool IsEmpty => false;

	public IEqualityComparer<TKey> KeyComparer => null;

	public IEqualityComparer<TValue> ValueComparer => null;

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

	ICollection<TKey> IDictionary<TKey, TValue>.Keys => null;

	ICollection<TValue> IDictionary<TKey, TValue>.Values => null;

	private MutationInput Origin => default;

	public TValue this[TKey key] => default;

	TValue IDictionary<TKey, TValue>.this[TKey key]
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	bool ICollection<KeyValuePair<TKey, TValue>>.IsReadOnly => false;

	bool IDictionary.IsFixedSize => false;

	bool IDictionary.IsReadOnly => false;

	ICollection IDictionary.Keys => null;

	ICollection IDictionary.Values => null;

	internal SortedInt32KeyNode<HashBucket> Root => null;

	object? IDictionary.this[object key]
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
	object ICollection.SyncRoot => null;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	bool ICollection.IsSynchronized => false;

	private ImmutableDictionary(SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket> root, ImmutableDictionary<TKey, TValue>.Comparers comparers, int count)
	{
	}

	private ImmutableDictionary(ImmutableDictionary<TKey, TValue>.Comparers comparers = null)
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

	public ImmutableDictionary<TKey, TValue>.Builder ToBuilder()
	{
		return null;
	}

	public ImmutableDictionary<TKey, TValue> Add(TKey key, TValue value)
	{
		return null;
	}

	public ImmutableDictionary<TKey, TValue> AddRange(IEnumerable<KeyValuePair<TKey, TValue>> pairs)
	{
		return null;
	}

	public ImmutableDictionary<TKey, TValue> SetItem(TKey key, TValue value)
	{
		return null;
	}

	public ImmutableDictionary<TKey, TValue> SetItems(IEnumerable<KeyValuePair<TKey, TValue>> items)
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

	public bool Contains(KeyValuePair<TKey, TValue> pair)
	{
		return false;
	}

	public bool TryGetValue(TKey key, [MaybeNullWhen(false)] out TValue value)
	{
		value = default;
		return false;
	}

	public bool TryGetKey(TKey equalKey, out TKey actualKey)
	{
		actualKey = default;
		return false;
	}

	public ImmutableDictionary<TKey, TValue> WithComparers(IEqualityComparer<TKey>? keyComparer, IEqualityComparer<TValue>? valueComparer)
	{
		return null;
	}

	public ImmutableDictionary<TKey, TValue> WithComparers(IEqualityComparer<TKey>? keyComparer)
	{
		return null;
	}

	public bool ContainsValue(TValue value)
	{
		return false;
	}

	public Enumerator GetEnumerator()
	{
		return default;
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

	private static ImmutableDictionary<TKey, TValue> EmptyWithComparers(ImmutableDictionary<TKey, TValue>.Comparers comparers)
	{
		return null;
	}

	private static bool TryCastToImmutableMap(IEnumerable<KeyValuePair<TKey, TValue>> sequence, [NotNullWhen(true)] out ImmutableDictionary<TKey, TValue> other)
	{
		other = null;
		return false;
	}

	private static bool ContainsKey(TKey key, ImmutableDictionary<TKey, TValue>.MutationInput origin)
	{
		return false;
	}

	private static bool Contains(KeyValuePair<TKey, TValue> keyValuePair, ImmutableDictionary<TKey, TValue>.MutationInput origin)
	{
		return false;
	}

	private static bool TryGetValue(TKey key, ImmutableDictionary<TKey, TValue>.MutationInput origin, [MaybeNullWhen(false)] out TValue value)
	{
		value = default;
		return false;
	}

	private static bool TryGetKey(TKey equalKey, ImmutableDictionary<TKey, TValue>.MutationInput origin, out TKey actualKey)
	{
		actualKey = default;
		return false;
	}

	private static ImmutableDictionary<TKey, TValue>.MutationResult Add(TKey key, TValue value, ImmutableDictionary<TKey, TValue>.KeyCollisionBehavior behavior, ImmutableDictionary<TKey, TValue>.MutationInput origin)
	{
		return default;
	}

	private static ImmutableDictionary<TKey, TValue>.MutationResult AddRange(IEnumerable<KeyValuePair<TKey, TValue>> items, ImmutableDictionary<TKey, TValue>.MutationInput origin, ImmutableDictionary<TKey, TValue>.KeyCollisionBehavior collisionBehavior = ImmutableDictionary<TKey, TValue>.KeyCollisionBehavior.ThrowIfValueDifferent)
	{
		return default;
	}

	private static ImmutableDictionary<TKey, TValue>.MutationResult Remove(TKey key, ImmutableDictionary<TKey, TValue>.MutationInput origin)
	{
		return default;
	}

	private static SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket> UpdateRoot(SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket> root, int hashCode, ImmutableDictionary<TKey, TValue>.HashBucket newBucket, IEqualityComparer<ImmutableDictionary<TKey, TValue>.HashBucket> hashBucketComparer)
	{
		return null;
	}

	private static ImmutableDictionary<TKey, TValue> Wrap(SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket> root, ImmutableDictionary<TKey, TValue>.Comparers comparers, int count)
	{
		return null;
	}

	private ImmutableDictionary<TKey, TValue> Wrap(SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket> root, int adjustedCountIfDifferentRoot)
	{
		return null;
	}

	private ImmutableDictionary<TKey, TValue> AddRange(IEnumerable<KeyValuePair<TKey, TValue>> pairs, bool avoidToHashMap)
	{
		return null;
	}
}
