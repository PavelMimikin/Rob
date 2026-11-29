using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Collections.Immutable;

internal static class ImmutableList
{
	public static ImmutableList<T> Create<T>() where T : notnull
	{
		return null;
	}

	public static ImmutableList<T> Create<T>(T item) where T : notnull
	{
		return null;
	}

	public static ImmutableList<T> CreateRange<T>(IEnumerable<T> items) where T : notnull
	{
		return null;
	}

	public static ImmutableList<T> Create<T>(params T[] items) where T : notnull
	{
		return null;
	}

	public static ImmutableList<T>.Builder CreateBuilder<T>() where T : notnull
	{
		return null;
	}

	public static ImmutableList<TSource> ToImmutableList<TSource>(this IEnumerable<TSource> source) where TSource : notnull
	{
		return null;
	}

	public static ImmutableList<TSource> ToImmutableList<TSource>(this ImmutableList<TSource>.Builder builder) where TSource : notnull
	{
		return null;
	}

	public static IImmutableList<T> Replace<T>(this IImmutableList<T> list, T oldValue, T newValue) where T : notnull
	{
		return null;
	}

	public static IImmutableList<T> Remove<T>(this IImmutableList<T> list, T value) where T : notnull
	{
		return null;
	}

	public static IImmutableList<T> RemoveRange<T>(this IImmutableList<T> list, IEnumerable<T> items) where T : notnull
	{
		return null;
	}

	public static int IndexOf<T>(this IImmutableList<T> list, T item) where T : notnull
	{
		return 0;
	}

	public static int IndexOf<T>(this IImmutableList<T> list, T item, IEqualityComparer<T>? equalityComparer) where T : notnull
	{
		return 0;
	}

	public static int IndexOf<T>(this IImmutableList<T> list, T item, int startIndex) where T : notnull
	{
		return 0;
	}

	public static int IndexOf<T>(this IImmutableList<T> list, T item, int startIndex, int count) where T : notnull
	{
		return 0;
	}

	public static int LastIndexOf<T>(this IImmutableList<T> list, T item) where T : notnull
	{
		return 0;
	}

	public static int LastIndexOf<T>(this IImmutableList<T> list, T item, IEqualityComparer<T>? equalityComparer) where T : notnull
	{
		return 0;
	}

	public static int LastIndexOf<T>(this IImmutableList<T> list, T item, int startIndex) where T : notnull
	{
		return 0;
	}

	public static int LastIndexOf<T>(this IImmutableList<T> list, T item, int startIndex, int count) where T : notnull
	{
		return 0;
	}
}
[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(ImmutableEnumerableDebuggerProxy<>))]
internal sealed class ImmutableList<T> : IImmutableList<T>, IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T>, IList<T>, ICollection<T>, IList, ICollection, IOrderedCollection<T>, IImmutableListQueries<T>, IStrongEnumerable<T, ImmutableList<T>.Enumerator> where T : notnull
{
	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(ImmutableListBuilderDebuggerProxy<>))]
	public sealed class Builder : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IList, ICollection, IOrderedCollection<T>, IImmutableListQueries<T>, IReadOnlyList<T>, IReadOnlyCollection<T>
	{
		private ImmutableList<T>.Node _root;

		private ImmutableList<T> _immutable;

		private int _version;

		private object _syncRoot;

		public int Count => 0;

		bool ICollection<T>.IsReadOnly => false;

		internal int Version => 0;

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
				return default;
			}
			set
			{
			}
		}

		T IOrderedCollection<T>.this[int index] => default;

		bool IList.IsFixedSize => false;

		bool IList.IsReadOnly => false;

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

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		bool ICollection.IsSynchronized => false;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		object ICollection.SyncRoot => null;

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

		public ImmutableList<T>.Enumerator GetEnumerator()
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

		public ImmutableList<TOutput> ConvertAll<TOutput>(Func<T, TOutput> converter) where TOutput : notnull
		{
			return null;
		}

		public bool Exists(Predicate<T> match)
		{
			return false;
		}

		public T Find(Predicate<T> match)
		{
			return default;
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
			return default;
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

		public int IndexOf(T item, int index, int count, IEqualityComparer<T>? equalityComparer)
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

		public void Sort(IComparer<T>? comparer)
		{
		}

		public void Sort(int index, int count, IComparer<T>? comparer)
		{
		}

		public int BinarySearch(T item)
		{
			return 0;
		}

		public int BinarySearch(T item, IComparer<T>? comparer)
		{
			return 0;
		}

		public int BinarySearch(int index, int count, T item, IComparer<T>? comparer)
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

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable, ISecurePooledObjectUser, IStrongEnumerator<T>
	{
		private static readonly SecureObjectPool<Stack<RefAsValueType<Node>>, Enumerator> s_EnumeratingStacks;

		private readonly Builder _builder = null;

		private readonly int _poolUserId = 0;

		private readonly int _startIndex = 0;

		private readonly int _count = 0;

		private int _remainingCount = 0;

		private readonly bool _reversed = false;

		private Node _root = null;

		private SecurePooledObject<Stack<RefAsValueType<Node>>> _stack = null;

		private Node _current = null;

		private int _enumeratingBuilderVersion = 0;

		int ISecurePooledObjectUser.PoolUserId => 0;

		public T Current => default;

		object? IEnumerator.Current => null;

		internal Enumerator(Node root, Builder? builder = null, int startIndex = -1, int count = -1, bool reversed = false)
		{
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

	[DebuggerDisplay("{_key}")]
	internal sealed class Node : IBinaryTree<T>, IBinaryTree, IEnumerable<T>, IEnumerable
	{
		internal static readonly Node EmptyNode;

		private T _key;

		private bool _frozen;

		private byte _height;

		private int _count;

		private ImmutableList<T>.Node _left;

		private ImmutableList<T>.Node _right;

		public bool IsEmpty => false;

		public int Height => 0;

		public Node? Left => null;

		IBinaryTree? IBinaryTree.Left => null;

		public Node? Right => null;

		IBinaryTree? IBinaryTree.Right => null;

		IBinaryTree<T>? IBinaryTree<T>.Left => null;

		IBinaryTree<T>? IBinaryTree<T>.Right => null;

		public T Value => default;

		public int Count => 0;

		internal T Key => default;

		internal T this[int index] => default;

		private int BalanceFactor => 0;

		private bool IsRightHeavy => false;

		private bool IsLeftHeavy => false;

		private bool IsBalanced => false;

		private Node()
		{
		}

		private Node(T key, ImmutableList<T>.Node left, ImmutableList<T>.Node right, bool frozen = false)
		{
		}

		internal ref T ItemRef(int index)
		{
			throw null;
		}

		public Enumerator GetEnumerator()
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

		internal Enumerator GetEnumerator(Builder builder)
		{
			return default;
		}

		internal static ImmutableList<T>.Node NodeTreeFromList(IOrderedCollection<T> items, int start, int length)
		{
			return null;
		}

		internal ImmutableList<T>.Node Add(T key)
		{
			return null;
		}

		internal ImmutableList<T>.Node Insert(int index, T key)
		{
			return null;
		}

		internal ImmutableList<T>.Node AddRange(IEnumerable<T> keys)
		{
			return null;
		}

		internal ImmutableList<T>.Node InsertRange(int index, IEnumerable<T> keys)
		{
			return null;
		}

		internal ImmutableList<T>.Node RemoveAt(int index)
		{
			return null;
		}

		internal ImmutableList<T>.Node RemoveAll(Predicate<T> match)
		{
			return null;
		}

		internal ImmutableList<T>.Node ReplaceAt(int index, T value)
		{
			return null;
		}

		internal ImmutableList<T>.Node Reverse()
		{
			return null;
		}

		internal ImmutableList<T>.Node Reverse(int index, int count)
		{
			return null;
		}

		internal ImmutableList<T>.Node Sort()
		{
			return null;
		}

		internal ImmutableList<T>.Node Sort(Comparison<T> comparison)
		{
			return null;
		}

		internal ImmutableList<T>.Node Sort(IComparer<T>? comparer)
		{
			return null;
		}

		internal ImmutableList<T>.Node Sort(int index, int count, IComparer<T>? comparer)
		{
			return null;
		}

		internal int BinarySearch(int index, int count, T item, IComparer<T>? comparer)
		{
			return 0;
		}

		internal int IndexOf(T item, IEqualityComparer<T>? equalityComparer)
		{
			return 0;
		}

		internal bool Contains(T item, IEqualityComparer<T> equalityComparer)
		{
			return false;
		}

		internal int IndexOf(T item, int index, int count, IEqualityComparer<T>? equalityComparer)
		{
			return 0;
		}

		internal int LastIndexOf(T item, int index, int count, IEqualityComparer<T>? equalityComparer)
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

		internal ImmutableList<TOutput>.Node ConvertAll<TOutput>(Func<T, TOutput> converter) where TOutput : notnull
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
			return default;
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
			return default;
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

		private ImmutableList<T>.Node RotateLeft()
		{
			return null;
		}

		private ImmutableList<T>.Node RotateRight()
		{
			return null;
		}

		private ImmutableList<T>.Node DoubleLeft()
		{
			return null;
		}

		private ImmutableList<T>.Node DoubleRight()
		{
			return null;
		}

		private ImmutableList<T>.Node Balance()
		{
			return null;
		}

		private ImmutableList<T>.Node BalanceLeft()
		{
			return null;
		}

		private ImmutableList<T>.Node BalanceRight()
		{
			return null;
		}

		private ImmutableList<T>.Node BalanceMany()
		{
			return null;
		}

		private ImmutableList<T>.Node MutateBoth(ImmutableList<T>.Node left, ImmutableList<T>.Node right)
		{
			return null;
		}

		private ImmutableList<T>.Node MutateLeft(ImmutableList<T>.Node left)
		{
			return null;
		}

		private ImmutableList<T>.Node MutateRight(ImmutableList<T>.Node right)
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static byte ParentHeight(ImmutableList<T>.Node left, ImmutableList<T>.Node right)
		{
			return 0;
		}

		private static int ParentCount(ImmutableList<T>.Node left, ImmutableList<T>.Node right)
		{
			return 0;
		}

		private ImmutableList<T>.Node MutateKey(T key)
		{
			return null;
		}

		private static ImmutableList<T>.Node CreateRange(IEnumerable<T> keys)
		{
			return null;
		}

		private static ImmutableList<T>.Node CreateLeaf(T key)
		{
			return null;
		}

		private static bool Contains(ImmutableList<T>.Node node, T value, IEqualityComparer<T> equalityComparer)
		{
			return false;
		}
	}

	public static readonly ImmutableList<T> Empty;

	private readonly ImmutableList<T>.Node _root;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	public bool IsEmpty => false;

	public int Count => 0;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	object ICollection.SyncRoot => null;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	bool ICollection.IsSynchronized => false;

	public T this[int index] => default;

	T IOrderedCollection<T>.this[int index] => default;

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

	bool ICollection<T>.IsReadOnly => false;

	bool IList.IsFixedSize => false;

	bool IList.IsReadOnly => false;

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

	internal Node Root => null;

	internal ImmutableList()
	{
	}

	private ImmutableList(ImmutableList<T>.Node root)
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

	public int BinarySearch(T item, IComparer<T>? comparer)
	{
		return 0;
	}

	public int BinarySearch(int index, int count, T item, IComparer<T>? comparer)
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

	public ImmutableList<T>.Builder ToBuilder()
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

	public ImmutableList<T> Remove(T value, IEqualityComparer<T>? equalityComparer)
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

	public ImmutableList<T> RemoveRange(IEnumerable<T> items, IEqualityComparer<T>? equalityComparer)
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

	public ImmutableList<T> Replace(T oldValue, T newValue, IEqualityComparer<T>? equalityComparer)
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

	public ImmutableList<T> Sort(IComparer<T>? comparer)
	{
		return null;
	}

	public ImmutableList<T> Sort(int index, int count, IComparer<T>? comparer)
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

	public ImmutableList<TOutput> ConvertAll<TOutput>(Func<T, TOutput> converter) where TOutput : notnull
	{
		return null;
	}

	public bool Exists(Predicate<T> match)
	{
		return false;
	}

	public T Find(Predicate<T> match)
	{
		return default;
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
		return default;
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

	public int IndexOf(T item, int index, int count, IEqualityComparer<T>? equalityComparer)
	{
		return 0;
	}

	public int LastIndexOf(T item, int index, int count, IEqualityComparer<T>? equalityComparer)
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

	public Enumerator GetEnumerator()
	{
		return default;
	}

	private static ImmutableList<T> WrapNode(ImmutableList<T>.Node root)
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

	private ImmutableList<T> Wrap(ImmutableList<T>.Node root)
	{
		return null;
	}

	private static ImmutableList<T> CreateRange(IEnumerable<T> items)
	{
		return null;
	}
}
