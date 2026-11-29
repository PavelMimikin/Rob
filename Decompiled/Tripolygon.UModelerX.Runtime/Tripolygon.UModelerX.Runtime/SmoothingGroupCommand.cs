using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

[Serializable]
public abstract class SmoothingGroupCommand : ElemSelectionCommand
{
	[SerializeField]
	protected int[] originalFaceIDs;

	[SerializeField]
	protected int[] originalFaceSmoothingMasks;

	public override UMXCommandModificationType ModificationType => UMXCommandModificationType.None;

	public override EdBuildHint BuildHint => EdBuildHint.None;

	[field: SerializeField]
	public int SmoothingGroupMask { get; set; }

	protected void StoreSmoothingGroup()
	{
	}

	protected abstract void SetSmoothingMask();

	private void RevertSmoothingMask()
	{
	}

	protected override void OnExecute(UMXCommandContext commandContext)
	{
	}

	protected override void OnUndo(UMXCommandContext commandContext)
	{
	}

	public SmoothingGroupCommand()
	{
	}

	public SmoothingGroupCommand(RenderableElemIDs inDeselectedElems, int mask)
	{
	}
}
