using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class UVMoveToCommand : UVPositionCommand
	{
		public enum UVMoveTarget
		{
			First = 0,
			Last = 1,
			Center = 2
		}

		[field: SerializeField]
		public bool AdjacentCollapse { get; set; }

		[field: SerializeField]
		public UVMoveTarget AlignmentType { get; set; }

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		private UVMoveToCommand()
		{
		}

		public UVMoveToCommand(UModelerXEditableMesh modelerMesh, IEnumerable<int> inUVIDs, UVMoveTarget inAlignmentType)
		{
		}
	}
}
