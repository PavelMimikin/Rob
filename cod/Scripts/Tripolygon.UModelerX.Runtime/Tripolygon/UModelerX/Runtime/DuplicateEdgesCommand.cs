using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class DuplicateEdgesCommand : UMXCompositeCommand
	{
		[field: SerializeField]
		public bool SelectEdges { get; set; }

		[field: SerializeField]
		public int[] EdgeIDs { get; set; }

		[field: SerializeField]
		public List<int> DuplicatedEdgeIDs { get; private set; }

		[field: SerializeField]
		public Dictionary<int, int> DictFromNewEdgeIDToOriginalEdgeID { get; private set; }

		protected override void ExecuteCommandsImpl()
		{
		}

		public DuplicateEdgesCommand()
		{
		}

		public DuplicateEdgesCommand(List<int> inEdgeIDs, bool bInSelectEdges = true)
		{
		}
	}
}
