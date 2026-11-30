using System;

namespace KdTree
{
	[Serializable]
	public class KdTreeNode<TKey, TValue>
	{
		public TKey[] Point;

		public TValue Value;

		internal KdTreeNode<TKey, TValue> LeftChild;

		internal KdTreeNode<TKey, TValue> RightChild;

		internal KdTreeNode<TKey, TValue> this[int compare]
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool IsLeaf
		{
			get
			{
				return false;
			}
		}

		public KdTreeNode()
		{
		}

		public KdTreeNode(TKey[] point, TValue value)
		{
		}

		public override string ToString()
		{
			return null;
		}
	}
}
