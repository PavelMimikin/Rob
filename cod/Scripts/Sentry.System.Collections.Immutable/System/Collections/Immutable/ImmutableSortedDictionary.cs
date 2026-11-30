using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Collections.Immutable
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class ImmutableSortedDictionary
	{
		public static ImmutableSortedDictionary<TKey, TValue> Create<TKey, TValue>()
		{
			return null;
		}

		public static ImmutableSortedDictionary<TKey, TValue> Create<TKey, TValue>([Nullable(new byte[] { 2, 1 })] IComparer<TKey> keyComparer)
		{
			return null;
		}

		public static ImmutableSortedDictionary<TKey, TValue> Create<TKey, TValue>([Nullable(new byte[] { 2, 1 })] IComparer<TKey> keyComparer, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<TValue> valueComparer)
		{
			return null;
		}

		public static ImmutableSortedDictionary<TKey, TValue> CreateRange<TKey, TValue>([Nullable(new byte[] { 1, 0, 1, 1 })] IEnumerable<KeyValuePair<TKey, TValue>> items)
		{
			return null;
		}

		public static ImmutableSortedDictionary<TKey, TValue> CreateRange<TKey, TValue>([Nullable(new byte[] { 2, 1 })] IComparer<TKey> keyComparer, [Nullable(new byte[] { 1, 0, 1, 1 })] IEnumerable<KeyValuePair<TKey, TValue>> items)
		{
			return null;
		}

		public static ImmutableSortedDictionary<TKey, TValue> CreateRange<TKey, TValue>([Nullable(new byte[] { 2, 1 })] IComparer<TKey> keyComparer, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<TValue> valueComparer, [Nullable(new byte[] { 1, 0, 1, 1 })] IEnumerable<KeyValuePair<TKey, TValue>> items)
		{
			return null;
		}

		public static ImmutableSortedDictionary<TKey, TValue>.Builder CreateBuilder<TKey, TValue>()
		{
			return null;
		}

		public static ImmutableSortedDictionary<TKey, TValue>.Builder CreateBuilder<TKey, TValue>([Nullable(new byte[] { 2, 1 })] IComparer<TKey> keyComparer)
		{
			return null;
		}

		public static ImmutableSortedDictionary<TKey, TValue>.Builder CreateBuilder<TKey, TValue>([Nullable(new byte[] { 2, 1 })] IComparer<TKey> keyComparer, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<TValue> valueComparer)
		{
			return null;
		}

		public static ImmutableSortedDictionary<TKey, TValue> ToImmutableSortedDictionary<TSource, TKey, TValue>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TValue> elementSelector, [Nullable(new byte[] { 2, 1 })] IComparer<TKey> keyComparer, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<TValue> valueComparer)
		{
			return null;
		}

		public static ImmutableSortedDictionary<TKey, TValue> ToImmutableSortedDictionary<TKey, TValue>(this ImmutableSortedDictionary<TKey, TValue>.Builder builder)
		{
			return null;
		}

		public static ImmutableSortedDictionary<TKey, TValue> ToImmutableSortedDictionary<TSource, TKey, TValue>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TValue> elementSelector, [Nullable(new byte[] { 2, 1 })] IComparer<TKey> keyComparer)
		{
			return null;
		}

		public static ImmutableSortedDictionary<TKey, TValue> ToImmutableSortedDictionary<TSource, TKey, TValue>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TValue> elementSelector)
		{
			return null;
		}

		public static ImmutableSortedDictionary<TKey, TValue> ToImmutableSortedDictionary<TKey, TValue>([Nullable(new byte[] { 1, 0, 1, 1 })] this IEnumerable<KeyValuePair<TKey, TValue>> source, [Nullable(new byte[] { 2, 1 })] IComparer<TKey> keyComparer, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<TValue> valueComparer)
		{
			return null;
		}

		public static ImmutableSortedDictionary<TKey, TValue> ToImmutableSortedDictionary<TKey, TValue>([Nullable(new byte[] { 1, 0, 1, 1 })] this IEnumerable<KeyValuePair<TKey, TValue>> source, [Nullable(new byte[] { 2, 1 })] IComparer<TKey> keyComparer)
		{
			return null;
		}

		public static ImmutableSortedDictionary<TKey, TValue> ToImmutableSortedDictionary<TKey, TValue>([Nullable(new byte[] { 1, 0, 1, 1 })] this IEnumerable<KeyValuePair<TKey, TValue>> source)
		{
			return null;
		}
	}
	[NullableContext(1)]
	[Nullable(0)]
	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(ImmutableDictionaryDebuggerProxy<, >))]
	internal sealed class ImmutableSortedDictionary<TKey, TValue> : IImmutableDictionary<TKey, TValue>, IReadOnlyDictionary<TKey, TValue>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IReadOnlyCollection<KeyValuePair<TKey, TValue>>, ISortKeyCollection<TKey>, IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IDictionary, ICollection
	{
		[Nullable(0)]
		[DebuggerDisplay("Count = {Count}")]
		[DebuggerTypeProxy(typeof(ImmutableSortedDictionaryBuilderDebuggerProxy<, >))]
		public sealed class Builder : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IReadOnlyDictionary<TKey, TValue>, IReadOnlyCollection<KeyValuePair<TKey, TValue>>, IDictionary, ICollection
		{
			private Node _root;

			private IComparer<TKey> _keyComparer;

			private IEqualityComparer<TValue> _valueComparer;

			private int _count;

			private ImmutableSortedDictionary<TKey, TValue> _immutable;

			private int _version;

			private object _syncRoot;

			ICollection<TKey> IDictionary<TKey, TValue>.Keys
			{
				get
				{
					return null;
				}
			}

			public IEnumerable<TKey> Keys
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

			public IEnumerable<TValue> Values
			{
				get
				{
					return null;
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

			internal int Version
			{
				get
				{
					return 0;
				}
			}

			[Nullable(new byte[] { 1, 0, 0 })]
			private Node Root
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

			public IComparer<TKey> KeyComparer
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

			internal Builder(ImmutableSortedDictionary<TKey, TValue> map)
			{
			}

			public ref TValue ValueRef(TKey key)
			{
				throw null;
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

			void ICollection.CopyTo(Array array, int index)
			{
			}

			public void Add(TKey key, TValue value)
			{
			}

			public bool ContainsKey(TKey key)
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

			public bool ContainsValue(TValue value)
			{
				return false;
			}

			public void AddRange([Nullable(new byte[] { 1, 0, 1, 1 })] IEnumerable<KeyValuePair<TKey, TValue>> items)
			{
			}

			public void RemoveRange(IEnumerable<TKey> keys)
			{
			}

			public TValue GetValueOrDefault(TKey key)
			{
				return default(TValue);
			}

			public TValue GetValueOrDefault(TKey key, TValue defaultValue)
			{
				return default(TValue);
			}

			public ImmutableSortedDictionary<TKey, TValue> ToImmutable()
			{
				return null;
			}
		}

		[NullableContext(0)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public struct Enumerator : IEnumerator<KeyValuePair<TKey, TValue>>, IEnumerator, IDisposable, ISecurePooledObjectUser
		{
			private static readonly SecureObjectPool<Stack<RefAsValueType<Node>>, Enumerator> s_enumeratingStacks;

			private readonly Builder _builder;

			private readonly int _poolUserId;

			private Node _root;

			private SecurePooledObject<Stack<RefAsValueType<Node>>> _stack;

			private Node _current;

			private int _enumeratingBuilderVersion;

			[Nullable(new byte[] { 0, 1, 1 })]
			public KeyValuePair<TKey, TValue> Current
			{
				get
				{
					return default(KeyValuePair<TKey, TValue>);
				}
			}

			int ISecurePooledObjectUser.PoolUserId
			{
				get
				{
					return 0;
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

			internal Enumerator([Nullable(new byte[] { 1, 0, 0 })] Node root, [Nullable(new byte[] { 2, 0, 0 })] Builder builder = null)
			{
				_builder = null;
				_poolUserId = 0;
				_root = null;
				_stack = null;
				_current = null;
				_enumeratingBuilderVersion = 0;
			}

			public void Dispose()
			{
			}

			public bool MoveNext()
			{
				return false;
			}

			public void Reset()
			{
			}

			internal void ThrowIfDisposed()
			{
			}

			private void ThrowIfChanged()
			{
			}

			private void PushLeft(Node node)
			{
			}
		}

		[Nullable(0)]
		[DebuggerDisplay("{_key} = {_value}")]
		internal sealed class Node : IBinaryTree<KeyValuePair<TKey, TValue>>, IBinaryTree, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
		{
			[Nullable(new byte[] { 1, 0, 0 })]
			internal static readonly Node EmptyNode;

			private readonly TKey _key;

			private readonly TValue _value;

			private bool _frozen;

			private byte _height;

			private Node _left;

			private Node _right;

			public bool IsEmpty
			{
				get
				{
					return false;
				}
			}

			[Nullable(new byte[] { 2, 0, 1, 1 })]
			IBinaryTree<KeyValuePair<TKey, TValue>> IBinaryTree<KeyValuePair<TKey, TValue>>.Left
			{
				get
				{
					return null;
				}
			}

			[Nullable(new byte[] { 2, 0, 1, 1 })]
			IBinaryTree<KeyValuePair<TKey, TValue>> IBinaryTree<KeyValuePair<TKey, TValue>>.Right
			{
				get
				{
					return null;
				}
			}

			public int Height
			{
				get
				{
					return 0;
				}
			}

			[Nullable(new byte[] { 2, 0, 0 })]
			public Node Left
			{
				get
				{
					return null;
				}
			}

			[Nullable(2)]
			IBinaryTree IBinaryTree.Left
			{
				get
				{
					return null;
				}
			}

			[Nullable(new byte[] { 2, 0, 0 })]
			public Node Right
			{
				get
				{
					return null;
				}
			}

			[Nullable(2)]
			IBinaryTree IBinaryTree.Right
			{
				get
				{
					return null;
				}
			}

			[Nullable(new byte[] { 0, 1, 1 })]
			public KeyValuePair<TKey, TValue> Value
			{
				get
				{
					return default(KeyValuePair<TKey, TValue>);
				}
			}

			int IBinaryTree.Count
			{
				get
				{
					return 0;
				}
			}

			internal IEnumerable<TKey> Keys
			{
				get
				{
					return null;
				}
			}

			internal IEnumerable<TValue> Values
			{
				get
				{
					return null;
				}
			}

			private Node()
			{
			}

			private Node(TKey key, TValue value, Node left, Node right, bool frozen = false)
			{
			}

			[NullableContext(0)]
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

			[NullableContext(0)]
			internal Enumerator GetEnumerator([Nullable(new byte[] { 1, 0, 0 })] Builder builder)
			{
				return default(Enumerator);
			}

			internal void CopyTo([Nullable(new byte[] { 1, 0, 1, 1 })] KeyValuePair<TKey, TValue>[] array, int arrayIndex, int dictionarySize)
			{
			}

			internal void CopyTo(Array array, int arrayIndex, int dictionarySize)
			{
			}

			internal static Node NodeTreeFromSortedDictionary(SortedDictionary<TKey, TValue> dictionary)
			{
				return null;
			}

			internal Node Add(TKey key, TValue value, IComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer, out bool mutated)
			{
				mutated = default(bool);
				return null;
			}

			internal Node SetItem(TKey key, TValue value, IComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer, out bool replacedExistingValue, out bool mutated)
			{
				replacedExistingValue = default(bool);
				mutated = default(bool);
				return null;
			}

			internal Node Remove(TKey key, IComparer<TKey> keyComparer, out bool mutated)
			{
				mutated = default(bool);
				return null;
			}

			internal ref TValue ValueRef(TKey key, IComparer<TKey> keyComparer)
			{
				throw null;
			}

			internal bool TryGetValue(TKey key, IComparer<TKey> keyComparer, [MaybeNullWhen(false)] out TValue value)
			{
				value = default(TValue);
				return false;
			}

			internal bool TryGetKey(TKey equalKey, IComparer<TKey> keyComparer, out TKey actualKey)
			{
				actualKey = default(TKey);
				return false;
			}

			internal bool ContainsKey(TKey key, IComparer<TKey> keyComparer)
			{
				return false;
			}

			internal bool ContainsValue(TValue value, IEqualityComparer<TValue> valueComparer)
			{
				return false;
			}

			internal bool Contains([Nullable(new byte[] { 0, 1, 1 })] KeyValuePair<TKey, TValue> pair, IComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer)
			{
				return false;
			}

			internal void Freeze()
			{
			}

			private static Node RotateLeft(Node tree)
			{
				return null;
			}

			private static Node RotateRight(Node tree)
			{
				return null;
			}

			private static Node DoubleLeft(Node tree)
			{
				return null;
			}

			private static Node DoubleRight(Node tree)
			{
				return null;
			}

			private static int Balance(Node tree)
			{
				return 0;
			}

			private static bool IsRightHeavy(Node tree)
			{
				return false;
			}

			private static bool IsLeftHeavy(Node tree)
			{
				return false;
			}

			private static Node MakeBalanced(Node tree)
			{
				return null;
			}

			private static Node NodeTreeFromList(IOrderedCollection<KeyValuePair<TKey, TValue>> items, int start, int length)
			{
				return null;
			}

			private Node SetOrAdd(TKey key, TValue value, IComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer, bool overwriteExistingValue, out bool replacedExistingValue, out bool mutated)
			{
				replacedExistingValue = default(bool);
				mutated = default(bool);
				return null;
			}

			private Node RemoveRecursive(TKey key, IComparer<TKey> keyComparer, out bool mutated)
			{
				mutated = default(bool);
				return null;
			}

			private Node Mutate(Node left = null, Node right = null)
			{
				return null;
			}

			private Node Search(TKey key, IComparer<TKey> keyComparer)
			{
				return null;
			}
		}

		public static readonly ImmutableSortedDictionary<TKey, TValue> Empty;

		private readonly Node _root;

		private readonly int _count;

		private readonly IComparer<TKey> _keyComparer;

		private readonly IEqualityComparer<TValue> _valueComparer;

		public IEqualityComparer<TValue> ValueComparer
		{
			get
			{
				return null;
			}
		}

		public bool IsEmpty
		{
			get
			{
				return false;
			}
		}

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public IEnumerable<TKey> Keys
		{
			get
			{
				return null;
			}
		}

		public IEnumerable<TValue> Values
		{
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

		bool ICollection<KeyValuePair<TKey, TValue>>.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		public IComparer<TKey> KeyComparer
		{
			get
			{
				return null;
			}
		}

		[Nullable(new byte[] { 1, 0, 0 })]
		internal Node Root
		{
			get
			{
				return null;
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

		internal ImmutableSortedDictionary([Nullable(new byte[] { 2, 1 })] IComparer<TKey> keyComparer = null, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<TValue> valueComparer = null)
		{
		}

		private ImmutableSortedDictionary(Node root, int count, IComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer)
		{
		}

		public ImmutableSortedDictionary<TKey, TValue> Clear()
		{
			return null;
		}

		IImmutableDictionary<TKey, TValue> IImmutableDictionary<TKey, TValue>.Clear()
		{
			return null;
		}

		public ref TValue ValueRef(TKey key)
		{
			throw null;
		}

		public Builder ToBuilder()
		{
			return null;
		}

		public ImmutableSortedDictionary<TKey, TValue> Add(TKey key, TValue value)
		{
			return null;
		}

		public ImmutableSortedDictionary<TKey, TValue> SetItem(TKey key, TValue value)
		{
			return null;
		}

		public ImmutableSortedDictionary<TKey, TValue> SetItems([Nullable(new byte[] { 1, 0, 1, 1 })] IEnumerable<KeyValuePair<TKey, TValue>> items)
		{
			return null;
		}

		public ImmutableSortedDictionary<TKey, TValue> AddRange([Nullable(new byte[] { 1, 0, 1, 1 })] IEnumerable<KeyValuePair<TKey, TValue>> items)
		{
			return null;
		}

		public ImmutableSortedDictionary<TKey, TValue> Remove(TKey value)
		{
			return null;
		}

		public ImmutableSortedDictionary<TKey, TValue> RemoveRange(IEnumerable<TKey> keys)
		{
			return null;
		}

		public ImmutableSortedDictionary<TKey, TValue> WithComparers([Nullable(new byte[] { 2, 1 })] IComparer<TKey> keyComparer, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<TValue> valueComparer)
		{
			return null;
		}

		public ImmutableSortedDictionary<TKey, TValue> WithComparers([Nullable(new byte[] { 2, 1 })] IComparer<TKey> keyComparer)
		{
			return null;
		}

		public bool ContainsValue(TValue value)
		{
			return false;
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

		void ICollection.CopyTo(Array array, int index)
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

		[NullableContext(0)]
		public Enumerator GetEnumerator()
		{
			return default(Enumerator);
		}

		private static ImmutableSortedDictionary<TKey, TValue> Wrap(Node root, int count, IComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer)
		{
			return null;
		}

		private static bool TryCastToImmutableMap(IEnumerable<KeyValuePair<TKey, TValue>> sequence, [NotNullWhen(true)] out ImmutableSortedDictionary<TKey, TValue> other)
		{
			other = null;
			return false;
		}

		private ImmutableSortedDictionary<TKey, TValue> AddRange(IEnumerable<KeyValuePair<TKey, TValue>> items, bool overwriteOnCollision, bool avoidToSortedMap)
		{
			return null;
		}

		private ImmutableSortedDictionary<TKey, TValue> Wrap(Node root, int adjustedCountIfDifferentRoot)
		{
			return null;
		}

		private ImmutableSortedDictionary<TKey, TValue> FillFromEmpty(IEnumerable<KeyValuePair<TKey, TValue>> items, bool overwriteOnCollision)
		{
			return null;
		}
	}
}
