using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class UVDetachCommand : UVEditorCompositeCommand
	{
		[SerializeField]
		private List<int> faceUpdateBackup;

		[SerializeField]
		public int UVChannel;

		[field: SerializeField]
		public int[] LoopIDs { get; set; }

		protected override void ExecuteCommandsImpl()
		{
		}

		private void UpdateIslands()
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		private UVDetachCommand()
		{
		}

		public UVDetachCommand(UModelerXEditableMesh modelerMesh, IEnumerable<int> inLoopIDs)
		{
		}
	}
}
