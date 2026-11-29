using System;
using UnityEngine;

namespace TalkSystem.TalkSystem.Runtime.Nodes;

[Serializable]
public class ConstantNode<T> : RuntimeNode
{
	[field: SerializeField]
	public T Value { get; private set; }

	public ConstantNode(T value)
	{
	}
}
