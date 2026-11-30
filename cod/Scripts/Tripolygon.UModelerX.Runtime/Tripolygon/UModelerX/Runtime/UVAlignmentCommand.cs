using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class UVAlignmentCommand : UVPositionCommand
	{
		public enum UVAlignmentAxis
		{
			X = 0,
			Y = 1,
			Auto = 2
		}

		public enum UVAlignmentType
		{
			Min = 0,
			Center = 1,
			Max = 2
		}

		[field: SerializeField]
		public bool AdjacentCollapse { get; set; }

		[field: SerializeField]
		public UVAlignmentAxis AlignmentAxis { get; set; }

		[field: SerializeField]
		public UVAlignmentType AlignmentType { get; set; }

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		private UVAlignmentCommand()
		{
		}

		public UVAlignmentCommand(UModelerXEditableMesh modelerMesh, bool inAdjacentCollapse, UVAlignmentAxis inAlignmentAxis, UVAlignmentType inAlignmentType)
		{
		}
	}
}
