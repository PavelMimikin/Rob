using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

[Serializable]
public class UVPlaneUnwrapCommand : UVPositionCommand
{
	public enum ProjectionAxis
	{
		Normal,
		View,
		X,
		Y,
		Z
	}

	[field: SerializeField]
	public int[] SelectedFaceIDs { get; set; }

	[field: SerializeField]
	public ProjectionAxis Axis { get; set; }

	[field: SerializeField]
	public bool Individual { get; set; }

	[field: SerializeField]
	public bool ProjectionReverse { get; set; }

	[field: SerializeField]
	public Matrix4x4 WorldToCameraMatrix
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	protected override void OnExecute(UMXCommandContext commandContext)
	{
	}

	private void ViewportUnwrap(int faceID, Matrix4x4 matrix)
	{
	}

	private UVPlaneUnwrapCommand()
	{
	}

	public UVPlaneUnwrapCommand(UModelerXEditableMesh modelerMesh, Matrix4x4 inWorldToCameraMatrix, IEnumerable<int> inSelectedFaceIDs, int uvChannel, ProjectionAxis inAxis, bool inIndividual, bool inProjectionReverse = false)
	{
	}
}
