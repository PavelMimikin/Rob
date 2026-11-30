using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class KillVertexCommand : UMXModelerCommandBase
	{
		[SerializeReference]
		private List<ICommand> killEdgeCmdList;

		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		[field: SerializeField]
		public int VertexID { get; set; }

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

		public KillVertexCommand()
		{
		}

		public KillVertexCommand(int inVertexID)
		{
		}

		public override void BackupData()
		{
		}
	}
}
