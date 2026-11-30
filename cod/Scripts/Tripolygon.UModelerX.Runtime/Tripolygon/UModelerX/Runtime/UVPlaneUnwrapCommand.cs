using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class UVPlaneUnwrapCommand : UVPositionCommand
	{
		public enum ProjectionAxis
		{
			Normal = 0,
			View = 1,
			X = 2,
			Y = 3,
			Z = 4
		}

		[field: SerializeField]
		public int[] SelectedFaceIDs { get; set; }

		[field: SerializeField]
		public ProjectionAxis Axis { get; set; }

		[field: SerializeField]
		public bool Individual { get; set; }

		[field: SerializeField]
		public bool ProjectionReverse { get; set; }

		[field: SerializeField]
		public Matrix4x4 WorldToCameraMatrix { get; set; }

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		private void ViewportUnwrap(int faceID, Matrix4x4 matrix)
		{
		}

		private UVPlaneUnwrapCommand()
		{
		}

		public UVPlaneUnwrapCommand(UModelerXEditableMesh modelerMesh, Matrix4x4 inWorldToCameraMatrix, IEnumerable<int> inSelectedFaceIDs, int uvChannel, ProjectionAxis inAxis, bool inIndividual, bool inProjectionReverse = false)
		{
		}
	}
}
