using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace System.Collections.Immutable;

internal static class ImmutableSortedSet
{
	public static ImmutableSortedSet<T> Create<T>() where T : notnull
	{
		return null;
	}

	public static ImmutableSortedSet<T> Create<T>(IComparer<T>? comparer) where T : notnull
	{
		return null;
	}

	public static ImmutableSortedSet<T> Create<T>(T item) where T : notnull
	{
		return null;
	}

	public static ImmutableSortedSet<T> Create<T>(IComparer<T>? comparer, T item) where T : notnull
	{
		return null;
	}

	public static ImmutableSortedSet<T> CreateRange<T>(IEnumerable<T> items) where T : notnull
	{
		return null;
	}

	public static ImmutableSortedSet<T> CreateRange<T>(IComparer<T>? comparer, IEnumerable<T> items) where T : notnull
	{
		return null;
	}

	public static ImmutableSortedSet<T> Create<T>(params T[] items) where T : notnull
	{
		return null;
	}

	public static ImmutableSortedSet<T> Create<T>(IComparer<T>? comparer, params T[] items) where T : notnull
	{
		return null;
	}

	public static ImmutableSortedSet<T>.Builder CreateBuilder<T>() where T : notnull
	{
		return null;
	}

	public static ImmutableSortedSet<T>.Builder CreateBuilder<T>(IComparer<T>? comparer) where T : notnull
	{
		return null;
	}

	public static ImmutableSortedSet<TSource> ToImmutableSortedSet<TSource>(this IEnumerable<TSource> source, IComparer<TSource>? comparer) where TSource : notnull
	{
		return null;
	}

	public static ImmutableSortedSet<TSource> ToImmutableSortedSet<TSource>(this IEnumerable<TSource> source) where TSource : notnull
	{
		return null;
	}

	public static ImmutableSortedSet<TSource> ToImmutableSortedSet<TSource>(this ImmutableSortedSet<TSource>.Builder builder) where TSource : notnull
	{
		return null;
	}
}
[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(ImmutableEnumerableDebuggerProxy<>))]
internal sealed class ImmutableSortedSet<T> : IImmutableSet<T>, IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable, ISortKeyCollection<T>, IReadOnlyList<T>, IList<T>, ICollection<T>, ISet<T>, IList, ICollection, IStrongEnumerable<T, ImmutableSortedSet<T>.Enumerator> where T : notnull
{
	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(ImmutableSortedSetBuilderDebuggerProxy<>))]
	public sealed class Builder : ISortKeyCollection<T>, IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable, ISet<T>, ICollection<T>, ICollection
	{
		private ImmutableSortedSet<T>.Node _root;

		private IComparer<T> _comparer;

		private ImmutableSortedSet<T> _immutable;

		private int _version;

		private object _syncRoot;

		public int Count => 0;

		bool ICollection<T>.IsReadOnly => false;

		public T this[int index] => default;

		public T? Max => default;

		public T? Min => default;

		public IComparer<T> KeyComparer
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

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		bool ICollection.IsSynchronized => false;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		object ICollection.SyncRoot => null;

		internal Builder(ImmutableSortedSet<T> set)
		{
		}

		public ref T ItemRef(int index)
		{
			throw null;
		}

		public bool Add(T item)
		{
			return false;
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

		public void Clear()
		{
		}

		public bool Contains(T item)
		{
			return false;
		}

		void ICollection<T>.CopyTo(T[] array, int arrayIndex)
		{
		}

		public bool Remove(T item)
		{
			return false;
		}

		public ImmutableSortedSet<T>.Enumerator GetEnumerator()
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

		public IEnumerable<T> Reverse()
		{
			return null;
		}

		public ImmutableSortedSet<T> ToImmutable()
		{
			return null;
		}

		public bool TryGetValue(T equalValue, out T actualValue)
		{
			actualValue = default;
			return false;
		}

		void ICollection.CopyTo(Array array, int arrayIndex)
		{
		}
	}

	private class ReverseEnumerable : IEnumerable<T>, IEnumerable
	{
		private readonly ImmutableSortedSet<T>.Node _root;

		internal ReverseEnumerable(ImmutableSortedSet<T>.Node root)
		{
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

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable, ISecurePooledObjectUser, IStrongEnumerator<T>
	{
		private static readonly SecureObjectPool<Stack<RefAsValueType<Node>>, Enumerator> s_enumeratingStacks;

		private readonly Builder _builder = null;

		private readonly int _poolUserId = 0;

		private readonly bool _reverse = false;

		private Node _root = null;

		private SecurePooledObject<Stack<RefAsValueType<Node>>> _stack = null;

		private Node _current = null;

		private int _enumeratingBuilderVersion = 0;

		int ISecurePooledObjectUser.PoolUserId => 0;

		public T Current => default;

		object? IEnumerator.Current => null;

		internal Enumerator(Node root, Builder? builder = null, bool reverse = false)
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

		private readonly T _key;

		private bool _frozen;

		private byte _height;

		private int _count;

		private ImmutableSortedSet<T>.Node _left;

		private ImmutableSortedSet<T>.Node _right;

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

		internal T? Max => default;

		internal T? Min => default;

		internal T this[int index] => default;

		private Node()
		{
		}

		private Node(T key, ImmutableSortedSet<T>.Node left, ImmutableSortedSet<T>.Node right, bool frozen = false)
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

		internal void CopyTo(T[] array, int arrayIndex)
		{
		}

		internal void CopyTo(Array array, int arrayIndex)
		{
		}

		internal ImmutableSortedSet<T>.Node Add(T key, IComparer<T> comparer, out bool mutated)
		{
			mutated = default;
			return null;
		}

		internal ImmutableSortedSet<T>.Node Remove(T key, IComparer<T> comparer, out bool mutated)
		{
			mutated = default;
			return null;
		}

		internal bool Contains(T key, IComparer<T> comparer)
		{
			return false;
		}

		internal void Freeze()
		{
		}

		internal ImmutableSortedSet<T>.Node Search(T key, IComparer<T> comparer)
		{
			return null;
		}

		internal int IndexOf(T key, IComparer<T> comparer)
		{
			return 0;
		}

		internal IEnumerator<T> Reverse()
		{
			return null;
		}

		private static ImmutableSortedSet<T>.Node RotateLeft(ImmutableSortedSet<T>.Node tree)
		{
			return null;
		}

		private static ImmutableSortedSet<T>.Node RotateRight(ImmutableSortedSet<T>.Node tree)
		{
			return null;
		}

		private static ImmutableSortedSet<T>.Node DoubleLeft(ImmutableSortedSet<T>.Node tree)
		{
			return null;
		}

		private static ImmutableSortedSet<T>.Node DoubleRight(ImmutableSortedSet<T>.Node tree)
		{
			return null;
		}

		private static int Balance(ImmutableSortedSet<T>.Node tree)
		{
			return 0;
		}

		private static bool IsRightHeavy(ImmutableSortedSet<T>.Node tree)
		{
			return false;
		}

		private static bool IsLeftHeavy(ImmutableSortedSet<T>.Node tree)
		{
			return false;
		}

		private static ImmutableSortedSet<T>.Node MakeBalanced(ImmutableSortedSet<T>.Node tree)
		{
			return null;
		}

		internal static ImmutableSortedSet<T>.Node NodeTreeFromList(IOrderedCollection<T> items, int start, int length)
		{
			return null;
		}

		private ImmutableSortedSet<T>.Node Mutate(ImmutableSortedSet<T>.Node left = null, ImmutableSortedSet<T>.Node right = null)
		{
			return null;
		}
	}

	private const float RefillOverIncrementalThreshold = 0.15f;

	public static readonly ImmutableSortedSet<T> Empty;

	private readonly ImmutableSortedSet<T>.Node _root;

	private readonly IComparer<T> _comparer;

	public T? Max => default;

	public T? Min => default;

	public bool IsEmpty => false;

	public int Count => 0;

	public IComparer<T> KeyComparer => null;

	internal IBinaryTree Root => null;

	public T this[int index] => default;

	bool ICollection<T>.IsReadOnly => false;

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

	bool IList.IsFixedSize => false;

	bool IList.IsReadOnly => false;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	object ICollection.SyncRoot => null;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	bool ICollection.IsSynchronized => false;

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

	internal ImmutableSortedSet(IComparer<T>? comparer = null)
	{
	}

	private ImmutableSortedSet(ImmutableSortedSet<T>.Node root, IComparer<T> comparer)
	{
	}

	public ImmutableSortedSet<T> Clear()
	{
		return null;
	}

	public ref T ItemRef(int index)
	{
		throw null;
	}

	public ImmutableSortedSet<T>.Builder ToBuilder()
	{
		return null;
	}

	public ImmutableSortedSet<T> Add(T value)
	{
		return null;
	}

	public ImmutableSortedSet<T> Remove(T value)
	{
		return null;
	}

	public bool TryGetValue(T equalValue, out T actualValue)
	{
		actualValue = default;
		return false;
	}

	public ImmutableSortedSet<T> Intersect(IEnumerable<T> other)
	{
		return null;
	}

	public ImmutableSortedSet<T> Except(IEnumerable<T> other)
	{
		return null;
	}

	public ImmutableSortedSet<T> SymmetricExcept(IEnumerable<T> other)
	{
		return null;
	}

	public ImmutableSortedSet<T> Union(IEnumerable<T> other)
	{
		return null;
	}

	public ImmutableSortedSet<T> WithComparer(IComparer<T>? comparer)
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

	public IEnumerable<T> Reverse()
	{
		return null;
	}

	public int IndexOf(T item)
	{
		return 0;
	}

	public bool Contains(T value)
	{
		return false;
	}

	IImmutableSet<T> IImmutableSet<T>.Clear()
	{
		return null;
	}

	IImmutableSet<T> IImmutableSet<T>.Add(T value)
	{
		return null;
	}

	IImmutableSet<T> IImmutableSet<T>.Remove(T value)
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

	IImmutableSet<T> IImmutableSet<T>.Union(IEnumerable<T> other)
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

	void IList<T>.Insert(int index, T item)
	{
	}

	void IList<T>.RemoveAt(int index)
	{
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

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public Enumerator GetEnumerator()
	{
		return default;
	}

	private static bool TryCastToImmutableSortedSet(IEnumerable<T> sequence, [NotNullWhen(true)] out ImmutableSortedSet<T> other)
	{
		other = null;
		return false;
	}

	private static ImmutableSortedSet<T> Wrap(ImmutableSortedSet<T>.Node root, IComparer<T> comparer)
	{
		return null;
	}

	private ImmutableSortedSet<T> UnionIncremental(IEnumerable<T> items)
	{
		return null;
	}

	private ImmutableSortedSet<T> Wrap(ImmutableSortedSet<T>.Node root)
	{
		return null;
	}

	private ImmutableSortedSet<T> LeafToRootRefill(IEnumerable<T> addedItems)
	{
		return null;
	}
}
