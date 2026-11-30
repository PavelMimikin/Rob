using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class PreExtrudeEdgesCommand : UMXCompositeCommand
	{
		[field: SerializeField]
		public bool SelectEdges { get; set; }

		[field: SerializeField]
		public int[] EdgeIDs { get; set; }

		protected override void ExecuteCommandsImpl()
		{
		}

		public PreExtrudeEdgesCommand()
		{
		}

		public PreExtrudeEdgesCommand(List<int> inEdgeIDs, bool bInSelectEdges = true)
		{
		}

		public override void BackupData()
		{
		}
	}
}
