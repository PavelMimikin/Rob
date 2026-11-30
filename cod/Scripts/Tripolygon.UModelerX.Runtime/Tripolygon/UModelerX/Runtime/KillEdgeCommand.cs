using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class KillEdgeCommand : UMXModelerCommandBase
	{
		[SerializeReference]
		private List<ICommand> killFaceCmdList;

		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		[field: SerializeField]
		public int EdgeID { get; set; }

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		public override bool Verify()
		{
			return false;
		}

		public KillEdgeCommand()
		{
		}

		public KillEdgeCommand(int inEdgeID)
		{
		}

		public override void BackupData()
		{
		}
	}
}
