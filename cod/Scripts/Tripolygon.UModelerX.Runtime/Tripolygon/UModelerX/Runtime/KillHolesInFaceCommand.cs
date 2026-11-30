using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class KillHolesInFaceCommand : UMXCompositeCommand
	{
		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		[field: SerializeField]
		public int[] FaceHoleIDs { get; set; }

		[field: SerializeField]
		public bool DeselectAll { get; set; }

		protected override void ExecuteCommandsImpl()
		{
		}

		public KillHolesInFaceCommand()
		{
		}

		public KillHolesInFaceCommand(List<int> inFaceHoleIDs, bool bInDeselectAll)
		{
		}

		public override void BackupData()
		{
		}
	}
}
