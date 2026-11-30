using System;
using UnityEngine;

namespace TalkSystem.TalkSystem.Runtime
{
	[Serializable]
	public abstract class RuntimeNode
	{
		[field: SerializeReference]
		public RuntimeNode[] Inputs { get; internal set; }

		[field: SerializeReference]
		public RuntimeNode[] Outputs { get; internal set; }
	}
}
