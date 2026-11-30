using System;
using UnityEngine;

namespace TalkSystem.TalkSystem.Runtime.Contexts
{
	[Serializable]
	public class NpcContextNode : RuntimeNode
	{
		[field: SerializeField]
		public NpcPhrase[] Phrases { get; private set; }

		[field: SerializeField]
		public bool ManualSkipTalk { get; private set; }

		public NpcContextNode(bool manualSkipTalk, NpcPhrase[] phrases)
		{
		}
	}
}
