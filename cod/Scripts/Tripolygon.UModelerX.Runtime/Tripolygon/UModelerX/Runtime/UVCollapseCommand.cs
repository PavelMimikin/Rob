using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class UVCollapseCommand : UVEditorCompositeCommand
	{
		[SerializeField]
		internal UVMoveToCommand.UVMoveTarget MergeType;

		[SerializeField]
		internal int[] UVIDs;

		protected override void ExecuteCommandsImpl()
		{
		}

		private UVCollapseCommand()
		{
		}

		public UVCollapseCommand(UModelerXEditableMesh modelerMesh, List<int> inUVIDs, UVMoveToCommand.UVMoveTarget inMergeType)
		{
		}
	}
}
