using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class UVAutoAlignmentCommand : UVPositionCommand
	{
		[field: SerializeField]
		public bool NotBreakFace { get; set; }

		[field: SerializeField]
		public bool AdjacentCollapse { get; set; }

		[field: SerializeField]
		public UVAlignmentCommand.UVAlignmentAxis AlignmentAxis { get; set; }

		[field: SerializeField]
		public UVAlignmentCommand.UVAlignmentType AlignmentType { get; set; }

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		private UVAutoAlignmentCommand()
		{
		}

		public UVAutoAlignmentCommand(UModelerXEditableMesh modelerMesh, int uvChannel, bool inAdjacentCollapse, bool inNotBreakFace, UVAlignmentCommand.UVAlignmentAxis inAlignmentAxis, UVAlignmentCommand.UVAlignmentType inAlignmentType)
		{
		}
	}
}
