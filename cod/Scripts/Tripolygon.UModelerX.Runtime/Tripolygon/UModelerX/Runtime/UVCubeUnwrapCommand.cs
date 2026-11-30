using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class UVCubeUnwrapCommand : UVPositionCommand, IUMXCommandUndoLabel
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

		string IUMXCommandUndoLabel.UndoRedoLabel
		{
			get
			{
				return null;
			}
		}

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		private UVCubeUnwrapCommand()
		{
		}

		public UVCubeUnwrapCommand(UModelerXEditableMesh modelerMesh, ProjectionAxis inAxis, bool inIndividual)
		{
		}
	}
}
