using System;
using TalkSystem.TalkSystem.Runtime.Primitives;
using UnityEngine;

namespace TalkSystem.TalkSystem.Runtime.Conditions
{
	[Serializable]
	public class PlayerRefNode : RuntimeNode
	{
		[field: SerializeField]
		public PlayerRefType Type { get; private set; }

		public PlayerRefNode(PlayerRefType type)
		{
		}
	}
}
