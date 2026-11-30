using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Collections.Immutable
{
	[NullableContext(1)]
	[Nullable(0)]
	[DebuggerDisplay("{_key} = {_value}")]
	internal sealed class SortedInt32KeyNode<TValue> : IBinaryTree
	{
		[NullableContext(0)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public struct Enumerator : IEnumerator<KeyValuePair<int, TValue>>, IEnumerator, IDisposable, ISecurePooledObjectUser
		{
			private static readonly SecureObjectPool<Stack<RefAsValueType<SortedInt32KeyNode<TValue>>>, Enumerator> s_enumeratingStacks;

			private readonly int _poolUserId;

			private SortedInt32KeyNode<TValue> _root;

			private SecurePooledObject<Stack<RefAsValueType<SortedInt32KeyNode<TValue>>>> _stack;

			private SortedInt32KeyNode<TValue> _current;

			[Nullable(new byte[] { 0, 1 })]
			public KeyValuePair<int, TValue> Current
			{
				get
				{
					return default(KeyValuePair<int, TValue>);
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

			[NullableContext(1)]
			internal Enumerator(SortedInt32KeyNode<TValue> root)
			{
				_poolUserId = 0;
				_root = null;
				_stack = null;
				_current = null;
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

			private void PushLeft(SortedInt32KeyNode<TValue> node)
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003Cget_Values_003Ed__26 : IEnumerable<TValue>, IEnumerable, IEnumerator<TValue>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private TValue _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			public SortedInt32KeyNode<TValue> _003C_003E4__this;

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
			public _003Cget_Values_003Ed__26(int _003C_003E1__state)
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

		internal static readonly SortedInt32KeyNode<TValue> EmptyNode;

		private readonly int _key;

		private readonly TValue _value;

		private bool _frozen;

		private byte _height;

		private SortedInt32KeyNode<TValue> _left;

		private SortedInt32KeyNode<TValue> _right;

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

		[Nullable(new byte[] { 2, 1 })]
		public SortedInt32KeyNode<TValue> Left
		{
			get
			{
				return null;
			}
		}

		[Nullable(new byte[] { 2, 1 })]
		public SortedInt32KeyNode<TValue> Right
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

		[Nullable(2)]
		IBinaryTree IBinaryTree.Right
		{
			get
			{
				return null;
			}
		}

		int IBinaryTree.Count
		{
			get
			{
				return 0;
			}
		}

		[Nullable(new byte[] { 0, 1 })]
		public KeyValuePair<int, TValue> Value
		{
			get
			{
				return default(KeyValuePair<int, TValue>);
			}
		}

		internal IEnumerable<TValue> Values
		{
			[IteratorStateMachine(typeof(SortedInt32KeyNode<>._003Cget_Values_003Ed__26))]
			get
			{
				return null;
			}
		}

		private SortedInt32KeyNode()
		{
		}

		private SortedInt32KeyNode(int key, TValue value, SortedInt32KeyNode<TValue> left, SortedInt32KeyNode<TValue> right, bool frozen = false)
		{
		}

		[NullableContext(0)]
		public Enumerator GetEnumerator()
		{
			return default(Enumerator);
		}

		internal SortedInt32KeyNode<TValue> SetItem(int key, TValue value, IEqualityComparer<TValue> valueComparer, out bool replacedExistingValue, out bool mutated)
		{
			replacedExistingValue = default(bool);
			mutated = default(bool);
			return null;
		}

		internal SortedInt32KeyNode<TValue> Remove(int key, out bool mutated)
		{
			mutated = default(bool);
			return null;
		}

		[NullableContext(2)]
		internal TValue GetValueOrDefault(int key)
		{
			return default(TValue);
		}

		internal bool TryGetValue(int key, [MaybeNullWhen(false)] out TValue value)
		{
			value = default(TValue);
			return false;
		}

		internal void Freeze([Nullable(new byte[] { 2, 0, 1 })] Action<KeyValuePair<int, TValue>> freezeAction = null)
		{
		}

		private static SortedInt32KeyNode<TValue> RotateLeft(SortedInt32KeyNode<TValue> tree)
		{
			return null;
		}

		private static SortedInt32KeyNode<TValue> RotateRight(SortedInt32KeyNode<TValue> tree)
		{
			return null;
		}

		private static SortedInt32KeyNode<TValue> DoubleLeft(SortedInt32KeyNode<TValue> tree)
		{
			return null;
		}

		private static SortedInt32KeyNode<TValue> DoubleRight(SortedInt32KeyNode<TValue> tree)
		{
			return null;
		}

		private static int Balance(SortedInt32KeyNode<TValue> tree)
		{
			return 0;
		}

		private static bool IsRightHeavy(SortedInt32KeyNode<TValue> tree)
		{
			return false;
		}

		private static bool IsLeftHeavy(SortedInt32KeyNode<TValue> tree)
		{
			return false;
		}

		private static SortedInt32KeyNode<TValue> MakeBalanced(SortedInt32KeyNode<TValue> tree)
		{
			return null;
		}

		private SortedInt32KeyNode<TValue> SetOrAdd(int key, TValue value, IEqualityComparer<TValue> valueComparer, bool overwriteExistingValue, out bool replacedExistingValue, out bool mutated)
		{
			replacedExistingValue = default(bool);
			mutated = default(bool);
			return null;
		}

		private SortedInt32KeyNode<TValue> RemoveRecursive(int key, out bool mutated)
		{
			mutated = default(bool);
			return null;
		}

		private SortedInt32KeyNode<TValue> Mutate(SortedInt32KeyNode<TValue> left = null, SortedInt32KeyNode<TValue> right = null)
		{
			return null;
		}
	}
}
