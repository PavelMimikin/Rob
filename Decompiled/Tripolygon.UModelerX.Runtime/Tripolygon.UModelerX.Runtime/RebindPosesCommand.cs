using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

[Serializable]
public class RebindPosesCommand : RiggingCommand
{
	public Vector3[] backupPositions;

	public override EdBuildHint BuildHint => EdBuildHint.None;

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
