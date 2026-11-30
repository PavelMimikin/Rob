using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class KillEdgesCommand : UMXCompositeCommand
	{
		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		[field: SerializeField]
		public int[] EdgeIDs { get; set; }

		protected override void ExecuteCommandsImpl()
		{
		}

		public KillEdgesCommand()
		{
		}

		public KillEdgesCommand(List<int> inEdgeIDs)
		{
		}

		public override void BackupData()
		{
		}
	}
}
