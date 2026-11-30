using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class TakeOutEdgeCommand : UMXCompositeCommand
	{
		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		[field: SerializeField]
		public int SplitEdgeID { get; set; }

		[field: SerializeField]
		public bool KillVertex { get; set; }

		protected override void ExecuteCommandsImpl()
		{
		}

		public TakeOutEdgeCommand()
		{
		}

		public TakeOutEdgeCommand(int inSplitEdgeID, bool inKillVertex)
		{
		}

		public override void BackupData()
		{
		}
	}
}
