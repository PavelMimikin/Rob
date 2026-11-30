using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace KdTree
{
	[Serializable]
	public class KdTree<TKey, TValue> : IKdTree<TKey, TValue>, IEnumerable<KdTreeNode<TKey, TValue>>, IEnumerable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003C_003Ec__DisplayClass35_0
		{
			public Stack<KdTreeNode<TKey, TValue>> left;

			public Stack<KdTreeNode<TKey, TValue>> right;
		}

		[CompilerGenerated]
		private sealed class _003CGetEnumerator_003Ed__35 : IEnumerator<KdTreeNode<TKey, TValue>>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private KdTreeNode<TKey, TValue> _003C_003E2__current;

			public KdTree<TKey, TValue> _003C_003E4__this;

			private _003C_003Ec__DisplayClass35_0 _003C_003E8__1;

			KdTreeNode<TKey, TValue> IEnumerator<KdTreeNode<TKey, TValue>>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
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
			public _003CGetEnumerator_003Ed__35(int _003C_003E1__state)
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

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		private int dimensions;

		private ITypeMath<TKey> typeMath;

		private KdTreeNode<TKey, TValue> root;

		public AddDuplicateBehavior AddDuplicateBehavior { get; private set; }

		public int Count { get; private set; }

		public KdTree(int dimensions, ITypeMath<TKey> typeMath)
		{
		}

		public KdTree(int dimensions, ITypeMath<TKey> typeMath, AddDuplicateBehavior addDuplicateBehavior)
		{
		}

		public bool Add(TKey[] point, TValue value)
		{
			return false;
		}

		private void ReaddChildNodes(KdTreeNode<TKey, TValue> removedNode)
		{
		}

		public void RemoveAt(TKey[] point)
		{
		}

		public KdTreeNode<TKey, TValue>[] GetNearestNeighbours(TKey[] point, int count)
		{
			return null;
		}

		private void AddNearestNeighbours(KdTreeNode<TKey, TValue> node, TKey[] target, HyperRect<TKey> rect, int depth, NearestNeighbourList<KdTreeNode<TKey, TValue>, TKey> nearestNeighbours, TKey maxSearchRadiusSquared)
		{
		}

		public KdTreeNode<TKey, TValue>[] RadialSearch(TKey[] center, TKey radius)
		{
			return null;
		}

		public KdTreeNode<TKey, TValue>[] RadialSearch(TKey[] center, TKey radius, int count)
		{
			return null;
		}

		private KdTreeNode<TKey, TValue>[] RadialSearch(TKey[] center, TKey radius, NearestNeighbourList<KdTreeNode<TKey, TValue>, TKey> nearestNeighbours)
		{
			return null;
		}

		public bool TryFindValueAt(TKey[] point, out TValue value)
		{
			value = default(TValue);
			return false;
		}

		public TValue FindValueAt(TKey[] point)
		{
			return default(TValue);
		}

		public bool TryFindValue(TValue value, out TKey[] point)
		{
			point = null;
			return false;
		}

		public TKey[] FindValue(TValue value)
		{
			return null;
		}

		private void AddNodeToStringBuilder(KdTreeNode<TKey, TValue> node, StringBuilder sb, int depth)
		{
		}

		public override string ToString()
		{
			return null;
		}

		private void AddNodesToList(KdTreeNode<TKey, TValue> node, List<KdTreeNode<TKey, TValue>> nodes)
		{
		}

		private void SortNodesArray(KdTreeNode<TKey, TValue>[] nodes, int byDimension, int fromIndex, int toIndex)
		{
		}

		private void AddNodesBalanced(KdTreeNode<TKey, TValue>[] nodes, int byDimension, int fromIndex, int toIndex)
		{
		}

		public void Balance()
		{
		}

		private void RemoveChildNodes(KdTreeNode<TKey, TValue> node)
		{
		}

		public void Clear()
		{
		}

		public void SaveToFile(string filename)
		{
		}

		public static KdTree<TKey, TValue> LoadFromFile(string filename)
		{
			return null;
		}

		[IteratorStateMachine(typeof(KdTree<, >._003CGetEnumerator_003Ed__35))]
		public IEnumerator<KdTreeNode<TKey, TValue>> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
