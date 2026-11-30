using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Collections.Immutable
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class ImmutableSortedSet
	{
		public static ImmutableSortedSet<T> Create<T>()
		{
			return null;
		}

		public static ImmutableSortedSet<T> Create<T>([Nullable(new byte[] { 2, 1 })] IComparer<T> comparer)
		{
			return null;
		}

		public static ImmutableSortedSet<T> Create<T>(T item)
		{
			return null;
		}

		public static ImmutableSortedSet<T> Create<T>([Nullable(new byte[] { 2, 1 })] IComparer<T> comparer, T item)
		{
			return null;
		}

		public static ImmutableSortedSet<T> CreateRange<T>(IEnumerable<T> items)
		{
			return null;
		}

		public static ImmutableSortedSet<T> CreateRange<T>([Nullable(new byte[] { 2, 1 })] IComparer<T> comparer, IEnumerable<T> items)
		{
			return null;
		}

		public static ImmutableSortedSet<T> Create<T>(params T[] items)
		{
			return null;
		}

		public static ImmutableSortedSet<T> Create<T>([Nullable(new byte[] { 2, 1 })] IComparer<T> comparer, params T[] items)
		{
			return null;
		}

		public static ImmutableSortedSet<T>.Builder CreateBuilder<T>()
		{
			return null;
		}

		public static ImmutableSortedSet<T>.Builder CreateBuilder<T>([Nullable(new byte[] { 2, 1 })] IComparer<T> comparer)
		{
			return null;
		}

		public static ImmutableSortedSet<TSource> ToImmutableSortedSet<TSource>(this IEnumerable<TSource> source, [Nullable(new byte[] { 2, 1 })] IComparer<TSource> comparer)
		{
			return null;
		}

		public static ImmutableSortedSet<TSource> ToImmutableSortedSet<TSource>(this IEnumerable<TSource> source)
		{
			return null;
		}

		public static ImmutableSortedSet<TSource> ToImmutableSortedSet<TSource>(this ImmutableSortedSet<TSource>.Builder builder)
		{
			return null;
		}
	}
	[NullableContext(1)]
	[Nullable(0)]
	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(ImmutableEnumerableDebuggerProxy<>))]
	internal sealed class ImmutableSortedSet<T> : IImmutableSet<T>, IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable, ISortKeyCollection<T>, IReadOnlyList<T>, IList<T>, ICollection<T>, ISet<T>, IList, ICollection, IStrongEnumerable<T, ImmutableSortedSet<T>.Enumerator>
	{
		[Nullable(0)]
		[DebuggerDisplay("Count = {Count}")]
		[DebuggerTypeProxy(typeof(ImmutableSortedSetBuilderDebuggerProxy<>))]
		public sealed class Builder : ISortKeyCollection<T>, IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable, ISet<T>, ICollection<T>, ICollection
		{
			private Node _root;

			private IComparer<T> _comparer;

			private ImmutableSortedSet<T> _immutable;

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

			public T this[int index]
			{
				get
				{
					return default(T);
				}
			}

			[Nullable(2)]
			public T Max
			{
				[NullableContext(2)]
				get
				{
					return default(T);
				}
			}

			[Nullable(2)]
			public T Min
			{
				[NullableContext(2)]
				get
				{
					return default(T);
				}
			}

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

			internal int Version
			{
				get
				{
					return 0;
				}
			}

			[Nullable(new byte[] { 1, 0 })]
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
				actualValue = default(T);
				return false;
			}

			void ICollection.CopyTo(Array array, int arrayIndex)
			{
			}
		}

		private class ReverseEnumerable : IEnumerable<T>, IEnumerable
		{
			private readonly Node _root;

			internal ReverseEnumerable(Node root)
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

		[NullableContext(0)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable, ISecurePooledObjectUser, IStrongEnumerator<T>
		{
			private static readonly SecureObjectPool<Stack<RefAsValueType<Node>>, Enumerator> s_enumeratingStacks;

			private readonly Builder _builder;

			private readonly int _poolUserId;

			private readonly bool _reverse;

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

			internal Enumerator([Nullable(new byte[] { 1, 0 })] Node root, [Nullable(new byte[] { 2, 0 })] Builder builder = null, bool reverse = false)
			{
				_builder = null;
				_poolUserId = 0;
				_reverse = false;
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

			private readonly T _key;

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

			[Nullable(2)]
			internal T Max
			{
				[NullableContext(2)]
				get
				{
					return default(T);
				}
			}

			[Nullable(2)]
			internal T Min
			{
				[NullableContext(2)]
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

			internal void CopyTo(T[] array, int arrayIndex)
			{
			}

			internal void CopyTo(Array array, int arrayIndex)
			{
			}

			internal Node Add(T key, IComparer<T> comparer, out bool mutated)
			{
				mutated = default(bool);
				return null;
			}

			internal Node Remove(T key, IComparer<T> comparer, out bool mutated)
			{
				mutated = default(bool);
				return null;
			}

			internal bool Contains(T key, IComparer<T> comparer)
			{
				return false;
			}

			internal void Freeze()
			{
			}

			internal Node Search(T key, IComparer<T> comparer)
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

			internal static Node NodeTreeFromList(IOrderedCollection<T> items, int start, int length)
			{
				return null;
			}

			private Node Mutate(Node left = null, Node right = null)
			{
				return null;
			}
		}

		private const float RefillOverIncrementalThreshold = 0.15f;

		public static readonly ImmutableSortedSet<T> Empty;

		private readonly Node _root;

		private readonly IComparer<T> _comparer;

		[Nullable(2)]
		public T Max
		{
			[NullableContext(2)]
			get
			{
				return default(T);
			}
		}

		[Nullable(2)]
		public T Min
		{
			[NullableContext(2)]
			get
			{
				return default(T);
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

		public IComparer<T> KeyComparer
		{
			get
			{
				return null;
			}
		}

		internal IBinaryTree Root
		{
			get
			{
				return null;
			}
		}

		public T this[int index]
		{
			get
			{
				return default(T);
			}
		}

		bool ICollection<T>.IsReadOnly
		{
			get
			{
				return false;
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

		internal ImmutableSortedSet([Nullable(new byte[] { 2, 1 })] IComparer<T> comparer = null)
		{
		}

		private ImmutableSortedSet(Node root, IComparer<T> comparer)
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

		public Builder ToBuilder()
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
			actualValue = default(T);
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

		public ImmutableSortedSet<T> WithComparer([Nullable(new byte[] { 2, 1 })] IComparer<T> comparer)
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

		[NullableContext(0)]
		public Enumerator GetEnumerator()
		{
			return default(Enumerator);
		}

		private static bool TryCastToImmutableSortedSet(IEnumerable<T> sequence, [NotNullWhen(true)] out ImmutableSortedSet<T> other)
		{
			other = null;
			return false;
		}

		private static ImmutableSortedSet<T> Wrap(Node root, IComparer<T> comparer)
		{
			return null;
		}

		private ImmutableSortedSet<T> UnionIncremental(IEnumerable<T> items)
		{
			return null;
		}

		private ImmutableSortedSet<T> Wrap(Node root)
		{
			return null;
		}

		private ImmutableSortedSet<T> LeafToRootRefill(IEnumerable<T> addedItems)
		{
			return null;
		}
	}
}
