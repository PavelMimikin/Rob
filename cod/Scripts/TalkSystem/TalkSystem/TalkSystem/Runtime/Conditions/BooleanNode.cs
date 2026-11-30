using System;
using TalkSystem.TalkSystem.Runtime.Primitives;
using UnityEngine;

namespace TalkSystem.TalkSystem.Runtime.Conditions
{
	[Serializable]
	public class BooleanNode : RuntimeNode
	{
		[field: SerializeField]
		public LogicType Type { get; private set; }

		public BooleanNode(LogicType type)
		{
		}
	}
}
