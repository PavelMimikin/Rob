using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class RebindPosesCommand : RiggingCommand
	{
		public Vector3[] backupPositions;

		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		public override void BackupData()
		{
		}

		public override void RestoreData()
		{
		}

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}
	}
}
