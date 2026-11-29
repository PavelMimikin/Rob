using System;
using Tripolygon.UModelerX.Runtime;
using UnityEngine;

namespace Tripolygon.UModelerX.Editor.Modelings;

[Serializable]
public abstract class EdgeFlagCommand : ExtraPoolCommand<EdEdgeFlagPool, EdEdgeFlag>
{
	[SerializeField]
	public int[] EdgeIDs;

	protected override int[] KeyIDs => null;

	public override EdBuildHint BuildHint => EdBuildHint.None;

	public override void BackupData()
	{
	}

	protected override void OnUndo(UMXCommandContext commandContext)
	{
	}
}
