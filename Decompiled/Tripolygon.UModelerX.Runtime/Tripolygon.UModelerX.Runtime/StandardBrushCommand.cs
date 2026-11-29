using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

[Serializable]
public class StandardBrushCommand : BrushCommand
{
	[SerializeField]
	private float intensity;

	private Vector3[] VertexMoveScaleNormal;

	private Dictionary<int, Vector3> backupVerteices;

	public bool Inverse { get; set; }

	public Vector3 Normal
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

	public StandardBrushCommand(float intensity)
	{
	}

	protected override bool ProcessBrush(EdMesh edMesh, int[] newVertices, float[] newStrengths)
	{
		return false;
	}
}
