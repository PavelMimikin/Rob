using System;
using Tripolygon.UModelerX.Runtime;
using UnityEngine;

namespace Tripolygon.UModelerX.Editor.Modelings;

[Serializable]
public abstract class CustomNormalCommand : ExtraPoolCommand<EdCustomNormalPool, EdCustomNormal>
{
	[SerializeField]
	public int[] LoopIDs;

	protected override int[] KeyIDs => null;

	public override EdBuildHint BuildHint => EdBuildHint.None;

	public override void BackupData()
	{
	}

	protected override void OnUndo(UMXCommandContext commandContext)
	{
	}

	protected override void UpdateHint()
	{
	}
}
