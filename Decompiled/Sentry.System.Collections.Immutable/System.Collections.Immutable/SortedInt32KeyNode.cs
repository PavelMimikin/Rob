using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Collections.Immutable;

[DebuggerDisplay("{_key} = {_value}")]
internal sealed class SortedInt32KeyNode<TValue> : IBinaryTree where TValue : notnull
{
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public struct Enumerator : IEnumerator<KeyValuePair<int, TValue>>, IEnumerator, IDisposable, ISecurePooledObjectUser
	{
		private static readonly SecureObjectPool<Stack<RefAsValueType<SortedInt32KeyNode<TValue>>>, Enumerator> s_enumeratingStacks;

		private readonly int _poolUserId = 0;

		private SortedInt32KeyNode<TValue> _root = null;

		private SecurePooledObject<Stack<RefAsValueType<SortedInt32KeyNode<TValue>>>> _stack = null;

		private SortedInt32KeyNode<TValue> _current = null;

		public KeyValuePair<int, TValue> Current => default;

		int ISecurePooledObjectUser.PoolUserId => 0;

		object IEnumerator.Current => null;

		internal Enumerator(SortedInt32KeyNode<TValue> root)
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

		private SortedInt32KeyNode<TValue>.Enumerator _003C_003E7__wrap1;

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

	public bool IsEmpty => false;

	public int Height => 0;

	public SortedInt32KeyNode<TValue>? Left => null;

	public SortedInt32KeyNode<TValue>? Right => null;

	IBinaryTree? IBinaryTree.Left => null;

	IBinaryTree? IBinaryTree.Right => null;

	int IBinaryTree.Count => 0;

	public KeyValuePair<int, TValue> Value => default;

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

	public Enumerator GetEnumerator()
	{
		return default;
	}

	internal SortedInt32KeyNode<TValue> SetItem(int key, TValue value, IEqualityComparer<TValue> valueComparer, out bool replacedExistingValue, out bool mutated)
	{
		replacedExistingValue = default;
		mutated = default;
		return null;
	}

	internal SortedInt32KeyNode<TValue> Remove(int key, out bool mutated)
	{
		mutated = default;
		return null;
	}

	internal TValue? GetValueOrDefault(int key)
	{
		return default;
	}

	internal bool TryGetValue(int key, [MaybeNullWhen(false)] out TValue value)
	{
		value = default;
		return false;
	}

	internal void Freeze(Action<KeyValuePair<int, TValue>>? freezeAction = null)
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
		replacedExistingValue = default;
		mutated = default;
		return null;
	}

	private SortedInt32KeyNode<TValue> RemoveRecursive(int key, out bool mutated)
	{
		mutated = default;
		return null;
	}

	private SortedInt32KeyNode<TValue> Mutate(SortedInt32KeyNode<TValue> left = null, SortedInt32KeyNode<TValue> right = null)
	{
		return null;
	}
}
