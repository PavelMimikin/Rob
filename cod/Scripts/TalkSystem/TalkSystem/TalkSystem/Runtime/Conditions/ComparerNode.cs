using System;
using TalkSystem.TalkSystem.Runtime.Primitives;
using UnityEngine;

namespace TalkSystem.TalkSystem.Runtime.Conditions
{
	[Serializable]
	public class ComparerNode : RuntimeNode
	{
		[field: SerializeField]
		public ComparerType Type { get; private set; }

		public ComparerNode(ComparerType type)
		{
		}
	}
}
