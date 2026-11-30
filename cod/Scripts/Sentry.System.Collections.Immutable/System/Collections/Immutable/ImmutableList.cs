using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Collections.Immutable
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class ImmutableList
	{
		public static ImmutableList<T> Create<T>()
		{
			return null;
		}

		public static ImmutableList<T> Create<T>(T item)
		{
			return null;
		}

		public static ImmutableList<T> CreateRange<T>(IEnumerable<T> items)
		{
			return null;
		}

		public static ImmutableList<T> Create<T>(params T[] items)
		{
			return null;
		}

		public static ImmutableList<T>.Builder CreateBuilder<T>()
		{
			return null;
		}

		public static ImmutableList<TSource> ToImmutableList<TSource>(this IEnumerable<TSource> source)
		{
			return null;
		}

		public static ImmutableList<TSource> ToImmutableList<TSource>(this ImmutableList<TSource>.Builder builder)
		{
			return null;
		}

		public static IImmutableList<T> Replace<T>(this IImmutableList<T> list, T oldValue, T newValue)
		{
			return null;
		}

		public static IImmutableList<T> Remove<T>(this IImmutableList<T> list, T value)
		{
			return null;
		}

		public static IImmutableList<T> RemoveRange<T>(this IImmutableList<T> list, IEnumerable<T> items)
		{
			return null;
		}

		public static int IndexOf<T>(this IImmutableList<T> list, T item)
		{
			return 0;
		}

		public static int IndexOf<T>(this IImmutableList<T> list, T item, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<T> equalityComparer)
		{
			return 0;
		}

		public static int IndexOf<T>(this IImmutableList<T> list, T item, int startIndex)
		{
			return 0;
		}

		public static int IndexOf<T>(this IImmutableList<T> list, T item, int startIndex, int count)
		{
			return 0;
		}

		public static int LastIndexOf<T>(this IImmutableList<T> list, T item)
		{
			return 0;
		}

		public static int LastIndexOf<T>(this IImmutableList<T> list, T item, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<T> equalityComparer)
		{
			return 0;
		}

		public static int LastIndexOf<T>(this IImmutableList<T> list, T item, int startIndex)
		{
			return 0;
		}

		public static int LastIndexOf<T>(this IImmutableList<T> list, T item, int startIndex, int count)
		{
			return 0;
		}
	}
	[NullableContext(1)]
	[Nullable(0)]
	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(ImmutableEnumerableDebuggerProxy<>))]
	internal sealed class ImmutableList<T> : IImmutableList<T>, IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T>, IList<T>, ICollection<T>, IList, ICollection, IOrderedCollection<T>, IImmutableListQueries<T>, IStrongEnumerable<T, ImmutableList<T>.Enumerator>
	{
		[Nullable(0)]
		[DebuggerDisplay("Count = {Count}")]
		[DebuggerTypeProxy(typeof(ImmutableListBuilderDebuggerProxy<>))]
		public sealed class Builder : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IList, ICollection, IOrderedCollection<T>, IImmutableListQueries<T>, IReadOnlyList<T>, IReadOnlyCollection<T>
		{
			private Node _root;

			private ImmutableList<T> _immutable;

			private int _version;

			private object _syncRoot;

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

			internal int Version
			{
				get
				{
					return 0;
				}
			}

			[Nullable(new byte[] { 1, 0 })]
			internal Node Root
			{
				get
				{
					return null;
				}
				private set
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

			T IOrderedCollection<T>.this[int index]
			{
				get
				{
					return default(T);
				}
			}

			bool IList.IsFixedSize
			{
				get
				{
					return false;
				}
			}

			bool IList.IsReadOnly
			{
				get
				{
					return false;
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

			internal Builder(ImmutableList<T> list)
			{
			}

			public ref T ItemRef(int index)
			{
				throw null;
			}

			public int IndexOf(T item)
			{
				return 0;
			}

			public void Insert(int index, T item)
			{
			}

			public void RemoveAt(int index)
			{
			}

			public void Add(T item)
			{
			}

			public void Clear()
			{
			}

			public bool Contains(T item)
			{
				return false;
			}

			public bool Remove(T item)
			{
				return false;
			}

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

			public void ForEach(Action<T> action)
			{
			}

			public void CopyTo(T[] array)
			{
			}

			public void CopyTo(T[] array, int arrayIndex)
			{
			}

			public void CopyTo(int index, T[] array, int arrayIndex, int count)
			{
			}

			public ImmutableList<T> GetRange(int index, int count)
			{
				return null;
			}

			public ImmutableList<TOutput> ConvertAll<TOutput>(Func<T, TOutput> converter)
			{
				return null;
			}

			public bool Exists(Predicate<T> match)
			{
				return false;
			}

			public T Find(Predicate<T> match)
			{
				return default(T);
			}

			public ImmutableList<T> FindAll(Predicate<T> match)
			{
				return null;
			}

			public int FindIndex(Predicate<T> match)
			{
				return 0;
			}

			public int FindIndex(int startIndex, Predicate<T> match)
			{
				return 0;
			}

			public int FindIndex(int startIndex, int count, Predicate<T> match)
			{
				return 0;
			}

			public T FindLast(Predicate<T> match)
			{
				return default(T);
			}

			public int FindLastIndex(Predicate<T> match)
			{
				return 0;
			}

			public int FindLastIndex(int startIndex, Predicate<T> match)
			{
				return 0;
			}

			public int FindLastIndex(int startIndex, int count, Predicate<T> match)
			{
				return 0;
			}

			public int IndexOf(T item, int index)
			{
				return 0;
			}

			public int IndexOf(T item, int index, int count)
			{
				return 0;
			}

			public int IndexOf(T item, int index, int count, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<T> equalityComparer)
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

			public bool TrueForAll(Predicate<T> match)
			{
				return false;
			}

			public void AddRange(IEnumerable<T> items)
			{
			}

			public void InsertRange(int index, IEnumerable<T> items)
			{
			}

			public int RemoveAll(Predicate<T> match)
			{
				return 0;
			}

			public void Reverse()
			{
			}

			public void Reverse(int index, int count)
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

			public int BinarySearch(T item)
			{
				return 0;
			}

			public int BinarySearch(T item, [Nullable(new byte[] { 2, 1 })] IComparer<T> comparer)
			{
				return 0;
			}

			public int BinarySearch(int index, int count, T item, [Nullable(new byte[] { 2, 1 })] IComparer<T> comparer)
			{
				return 0;
			}

			public ImmutableList<T> ToImmutable()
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

			void ICollection.CopyTo(Array array, int arrayIndex)
			{
			}
		}

		[NullableContext(0)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable, ISecurePooledObjectUser, IStrongEnumerator<T>
		{
			private static readonly SecureObjectPool<Stack<RefAsValueType<Node>>, Enumerator> s_EnumeratingStacks;

			private readonly Builder _builder;

			private readonly int _poolUserId;

			private readonly int _startIndex;

			private readonly int _count;

			private int _remainingCount;

			private readonly bool _reversed;

			private Node _root;

			private SecurePooledObject<Stack<RefAsValueType<Node>>> _stack;

			private Node _current;

			private int _enumeratingBuilderVersion;

			int ISecurePooledObjectUser.PoolUserId
			{
				get
				{
					return 0;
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

			[Nullable(2)]
			object IEnumerator.Current
			{
				get
				{
					return null;
				}
			}

			internal Enumerator([Nullable(new byte[] { 1, 0 })] Node root, [Nullable(new byte[] { 2, 0 })] Builder builder = null, int startIndex = -1, int count = -1, bool reversed = false)
			{
				_builder = null;
				_poolUserId = 0;
				_startIndex = 0;
				_count = 0;
				_remainingCount = 0;
				_reversed = false;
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

			private void ResetStack()
			{
			}

			private Node NextBranch(Node node)
			{
				return null;
			}

			private Node PreviousBranch(Node node)
			{
				return null;
			}

			private void ThrowIfDisposed()
			{
			}

			private void ThrowIfChanged()
			{
			}

			private void PushNext(Node node)
			{
			}
		}

		[Nullable(0)]
		[DebuggerDisplay("{_key}")]
		internal sealed class Node : IBinaryTree<T>, IBinaryTree, IEnumerable<T>, IEnumerable
		{
			[Nullable(new byte[] { 1, 0 })]
			internal static readonly Node EmptyNode;

			private T _key;

			private bool _frozen;

			private byte _height;

			private int _count;

			private Node _left;

			private Node _right;

			public bool IsEmpty
			{
				get
				{
					return false;
				}
			}

			public int Height
			{
				get
				{
					return 0;
				}
			}

			[Nullable(new byte[] { 2, 0 })]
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

			[Nullable(new byte[] { 2, 0 })]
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

			[Nullable(new byte[] { 2, 1 })]
			IBinaryTree<T> IBinaryTree<T>.Left
			{
				get
				{
					return null;
				}
			}

			[Nullable(new byte[] { 2, 1 })]
			IBinaryTree<T> IBinaryTree<T>.Right
			{
				get
				{
					return null;
				}
			}

			public T Value
			{
				get
				{
					return default(T);
				}
			}

			public int Count
			{
				get
				{
					return 0;
				}
			}

			internal T Key
			{
				get
				{
					return default(T);
				}
			}

			internal T this[int index]
			{
				get
				{
					return default(T);
				}
			}

			private int BalanceFactor
			{
				get
				{
					return 0;
				}
			}

			private bool IsRightHeavy
			{
				get
				{
					return false;
				}
			}

			private bool IsLeftHeavy
			{
				get
				{
					return false;
				}
			}

			private bool IsBalanced
			{
				get
				{
					return false;
				}
			}

			private Node()
			{
			}

			private Node(T key, Node left, Node right, bool frozen = false)
			{
			}

			internal ref T ItemRef(int index)
			{
				throw null;
			}

			[NullableContext(0)]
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

			[NullableContext(0)]
			internal Enumerator GetEnumerator([Nullable(new byte[] { 1, 0 })] Builder builder)
			{
				return default(Enumerator);
			}

			internal static Node NodeTreeFromList(IOrderedCollection<T> items, int start, int length)
			{
				return null;
			}

			internal Node Add(T key)
			{
				return null;
			}

			internal Node Insert(int index, T key)
			{
				return null;
			}

			internal Node AddRange(IEnumerable<T> keys)
			{
				return null;
			}

			internal Node InsertRange(int index, IEnumerable<T> keys)
			{
				return null;
			}

			internal Node RemoveAt(int index)
			{
				return null;
			}

			internal Node RemoveAll(Predicate<T> match)
			{
				return null;
			}

			internal Node ReplaceAt(int index, T value)
			{
				return null;
			}

			internal Node Reverse()
			{
				return null;
			}

			internal Node Reverse(int index, int count)
			{
				return null;
			}

			internal Node Sort()
			{
				return null;
			}

			internal Node Sort(Comparison<T> comparison)
			{
				return null;
			}

			internal Node Sort([Nullable(new byte[] { 2, 1 })] IComparer<T> comparer)
			{
				return null;
			}

			internal Node Sort(int index, int count, [Nullable(new byte[] { 2, 1 })] IComparer<T> comparer)
			{
				return null;
			}

			internal int BinarySearch(int index, int count, T item, [Nullable(new byte[] { 2, 1 })] IComparer<T> comparer)
			{
				return 0;
			}

			internal int IndexOf(T item, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<T> equalityComparer)
			{
				return 0;
			}

			internal bool Contains(T item, IEqualityComparer<T> equalityComparer)
			{
				return false;
			}

			internal int IndexOf(T item, int index, int count, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<T> equalityComparer)
			{
				return 0;
			}

			internal int LastIndexOf(T item, int index, int count, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<T> equalityComparer)
			{
				return 0;
			}

			internal void CopyTo(T[] array)
			{
			}

			internal void CopyTo(T[] array, int arrayIndex)
			{
			}

			internal void CopyTo(int index, T[] array, int arrayIndex, int count)
			{
			}

			internal void CopyTo(Array array, int arrayIndex)
			{
			}

			internal ImmutableList<TOutput>.Node ConvertAll<TOutput>(Func<T, TOutput> converter)
			{
				return null;
			}

			internal bool TrueForAll(Predicate<T> match)
			{
				return false;
			}

			internal bool Exists(Predicate<T> match)
			{
				return false;
			}

			internal T Find(Predicate<T> match)
			{
				return default(T);
			}

			internal ImmutableList<T> FindAll(Predicate<T> match)
			{
				return null;
			}

			internal int FindIndex(Predicate<T> match)
			{
				return 0;
			}

			internal int FindIndex(int startIndex, Predicate<T> match)
			{
				return 0;
			}

			internal int FindIndex(int startIndex, int count, Predicate<T> match)
			{
				return 0;
			}

			internal T FindLast(Predicate<T> match)
			{
				return default(T);
			}

			internal int FindLastIndex(Predicate<T> match)
			{
				return 0;
			}

			internal int FindLastIndex(int startIndex, Predicate<T> match)
			{
				return 0;
			}

			internal int FindLastIndex(int startIndex, int count, Predicate<T> match)
			{
				return 0;
			}

			internal void Freeze()
			{
			}

			private Node RotateLeft()
			{
				return null;
			}

			private Node RotateRight()
			{
				return null;
			}

			private Node DoubleLeft()
			{
				return null;
			}

			private Node DoubleRight()
			{
				return null;
			}

			private Node Balance()
			{
				return null;
			}

			private Node BalanceLeft()
			{
				return null;
			}

			private Node BalanceRight()
			{
				return null;
			}

			private Node BalanceMany()
			{
				return null;
			}

			private Node MutateBoth(Node left, Node right)
			{
				return null;
			}

			private Node MutateLeft(Node left)
			{
				return null;
			}

			private Node MutateRight(Node right)
			{
				return null;
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			private static byte ParentHeight(Node left, Node right)
			{
				return 0;
			}

			private static int ParentCount(Node left, Node right)
			{
				return 0;
			}

			private Node MutateKey(T key)
			{
				return null;
			}

			private static Node CreateRange(IEnumerable<T> keys)
			{
				return null;
			}

			private static Node CreateLeaf(T key)
			{
				return null;
			}

			private static bool Contains(Node node, T value, IEqualityComparer<T> equalityComparer)
			{
				return false;
			}
		}

		public static readonly ImmutableList<T> Empty;

		private readonly Node _root;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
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

		public T this[int index]
		{
			get
			{
				return default(T);
			}
		}

		T IOrderedCollection<T>.this[int index]
		{
			get
			{
				return default(T);
			}
		}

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

		bool ICollection<T>.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		bool IList.IsReadOnly
		{
			get
			{
				return false;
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

		[Nullable(new byte[] { 1, 0 })]
		internal Node Root
		{
			get
			{
				return null;
			}
		}

		internal ImmutableList()
		{
		}

		private ImmutableList(Node root)
		{
		}

		public ImmutableList<T> Clear()
		{
			return null;
		}

		public int BinarySearch(T item)
		{
			return 0;
		}

		public int BinarySearch(T item, [Nullable(new byte[] { 2, 1 })] IComparer<T> comparer)
		{
			return 0;
		}

		public int BinarySearch(int index, int count, T item, [Nullable(new byte[] { 2, 1 })] IComparer<T> comparer)
		{
			return 0;
		}

		IImmutableList<T> IImmutableList<T>.Clear()
		{
			return null;
		}

		public ref T ItemRef(int index)
		{
			throw null;
		}

		public Builder ToBuilder()
		{
			return null;
		}

		public ImmutableList<T> Add(T value)
		{
			return null;
		}

		public ImmutableList<T> AddRange(IEnumerable<T> items)
		{
			return null;
		}

		public ImmutableList<T> Insert(int index, T item)
		{
			return null;
		}

		public ImmutableList<T> InsertRange(int index, IEnumerable<T> items)
		{
			return null;
		}

		public ImmutableList<T> Remove(T value)
		{
			return null;
		}

		public ImmutableList<T> Remove(T value, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<T> equalityComparer)
		{
			return null;
		}

		public ImmutableList<T> RemoveRange(int index, int count)
		{
			return null;
		}

		public ImmutableList<T> RemoveRange(IEnumerable<T> items)
		{
			return null;
		}

		public ImmutableList<T> RemoveRange(IEnumerable<T> items, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<T> equalityComparer)
		{
			return null;
		}

		public ImmutableList<T> RemoveAt(int index)
		{
			return null;
		}

		public ImmutableList<T> RemoveAll(Predicate<T> match)
		{
			return null;
		}

		public ImmutableList<T> SetItem(int index, T value)
		{
			return null;
		}

		public ImmutableList<T> Replace(T oldValue, T newValue)
		{
			return null;
		}

		public ImmutableList<T> Replace(T oldValue, T newValue, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<T> equalityComparer)
		{
			return null;
		}

		public ImmutableList<T> Reverse()
		{
			return null;
		}

		public ImmutableList<T> Reverse(int index, int count)
		{
			return null;
		}

		public ImmutableList<T> Sort()
		{
			return null;
		}

		public ImmutableList<T> Sort(Comparison<T> comparison)
		{
			return null;
		}

		public ImmutableList<T> Sort([Nullable(new byte[] { 2, 1 })] IComparer<T> comparer)
		{
			return null;
		}

		public ImmutableList<T> Sort(int index, int count, [Nullable(new byte[] { 2, 1 })] IComparer<T> comparer)
		{
			return null;
		}

		public void ForEach(Action<T> action)
		{
		}

		public void CopyTo(T[] array)
		{
		}

		public void CopyTo(T[] array, int arrayIndex)
		{
		}

		public void CopyTo(int index, T[] array, int arrayIndex, int count)
		{
		}

		public ImmutableList<T> GetRange(int index, int count)
		{
			return null;
		}

		public ImmutableList<TOutput> ConvertAll<TOutput>(Func<T, TOutput> converter)
		{
			return null;
		}

		public bool Exists(Predicate<T> match)
		{
			return false;
		}

		public T Find(Predicate<T> match)
		{
			return default(T);
		}

		public ImmutableList<T> FindAll(Predicate<T> match)
		{
			return null;
		}

		public int FindIndex(Predicate<T> match)
		{
			return 0;
		}

		public int FindIndex(int startIndex, Predicate<T> match)
		{
			return 0;
		}

		public int FindIndex(int startIndex, int count, Predicate<T> match)
		{
			return 0;
		}

		public T FindLast(Predicate<T> match)
		{
			return default(T);
		}

		public int FindLastIndex(Predicate<T> match)
		{
			return 0;
		}

		public int FindLastIndex(int startIndex, Predicate<T> match)
		{
			return 0;
		}

		public int FindLastIndex(int startIndex, int count, Predicate<T> match)
		{
			return 0;
		}

		public int IndexOf(T item, int index, int count, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<T> equalityComparer)
		{
			return 0;
		}

		public int LastIndexOf(T item, int index, int count, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<T> equalityComparer)
		{
			return 0;
		}

		public bool TrueForAll(Predicate<T> match)
		{
			return false;
		}

		public bool Contains(T value)
		{
			return false;
		}

		public int IndexOf(T value)
		{
			return 0;
		}

		IImmutableList<T> IImmutableList<T>.Add(T value)
		{
			return null;
		}

		IImmutableList<T> IImmutableList<T>.AddRange(IEnumerable<T> items)
		{
			return null;
		}

		IImmutableList<T> IImmutableList<T>.Insert(int index, T item)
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

		IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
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

		void ICollection.CopyTo(Array array, int arrayIndex)
		{
		}

		int IList.Add(object value)
		{
			return 0;
		}

		void IList.RemoveAt(int index)
		{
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

		[NullableContext(0)]
		public Enumerator GetEnumerator()
		{
			return default(Enumerator);
		}

		private static ImmutableList<T> WrapNode(Node root)
		{
			return null;
		}

		private static bool TryCastToImmutableList(IEnumerable<T> sequence, [NotNullWhen(true)] out ImmutableList<T> other)
		{
			other = null;
			return false;
		}

		private static bool IsCompatibleObject(object value)
		{
			return false;
		}

		private ImmutableList<T> Wrap(Node root)
		{
			return null;
		}

		private static ImmutableList<T> CreateRange(IEnumerable<T> items)
		{
			return null;
		}
	}
}
