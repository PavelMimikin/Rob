using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class UVSpaceCommand : UVPositionCommand
	{
		public enum UVSpaceAxis
		{
			X = 0,
			Y = 1
		}

		[field: SerializeField]
		public UVSpaceAxis AlignmentAxis { get; set; }

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		private UVSpaceCommand()
		{
		}

		public UVSpaceCommand(UModelerXEditableMesh modelerMesh, List<int> inUVIDs, UVSpaceAxis inAlignmentAxis)
		{
		}
	}
}
