using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class MergeUVCommand : UVEditorCompositeCommand
	{
		[SerializeField]
		private List<int> faceUpdateBackup;

		[field: SerializeField]
		public List<int> UVIDList { get; set; }

		public List<int> LoopIDList { get; set; }

		protected override void ExecuteCommandsImpl()
		{
		}

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		private void UpdateIslands()
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		protected void UpdateLoops()
		{
		}

		public MergeUVCommand()
		{
		}

		public MergeUVCommand(IEnumerable<int> inUVIDList)
		{
		}
	}
}
