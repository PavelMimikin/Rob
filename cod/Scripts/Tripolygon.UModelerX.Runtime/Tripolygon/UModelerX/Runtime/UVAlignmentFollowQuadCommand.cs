using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class UVAlignmentFollowQuadCommand : UVPositionCommand
	{
		[field: SerializeField]
		public int[] FaceIDs { get; set; }

		[field: SerializeField]
		public int AnchorFaceID { get; set; }

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		private UVAlignmentFollowQuadCommand()
		{
		}

		public UVAlignmentFollowQuadCommand(UModelerXEditableMesh modelerMesh, int inAnchorFaceID, IEnumerable<int> inFaceIDs = null)
		{
		}
	}
}
