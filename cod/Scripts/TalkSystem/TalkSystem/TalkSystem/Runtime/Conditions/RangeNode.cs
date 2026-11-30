using System;
using UnityEngine;

namespace TalkSystem.TalkSystem.Runtime.Conditions
{
	[Serializable]
	public class RangeNode : RuntimeNode
	{
		[field: SerializeField]
		public int Min { get; private set; }

		[field: SerializeField]
		public int Max { get; private set; }

		public RangeNode(int min, int max)
		{
		}
	}
}
