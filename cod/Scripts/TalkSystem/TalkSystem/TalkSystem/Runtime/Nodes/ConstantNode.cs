using System;

namespace TalkSystem.TalkSystem.Runtime.Nodes
{
	[Serializable]
	public class ConstantNode<T> : RuntimeNode
	{
		public T Value { get; private set; }

		public ConstantNode(T value)
		{
		}
	}
}
