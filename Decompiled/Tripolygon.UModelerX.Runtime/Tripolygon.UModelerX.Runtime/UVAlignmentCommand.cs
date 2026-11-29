using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

[Serializable]
public class UVAlignmentCommand : UVPositionCommand
{
	public enum UVAlignmentAxis
	{
		X,
		Y,
		Auto
	}

	public enum UVAlignmentType
	{
		Min,
		Center,
		Max
	}

	[field: SerializeField]
	public bool AdjacentCollapse { get; set; }

	[field: SerializeField]
	public UVAlignmentAxis AlignmentAxis { get; set; }

	[field: SerializeField]
	public UVAlignmentType AlignmentType { get; set; }

	protected override void OnExecute(UMXCommandContext commandContext)
	{
	}

	private UVAlignmentCommand()
	{
	}

	public UVAlignmentCommand(UModelerXEditableMesh modelerMesh, bool inAdjacentCollapse, UVAlignmentAxis inAlignmentAxis, UVAlignmentType inAlignmentType)
	{
	}
}
