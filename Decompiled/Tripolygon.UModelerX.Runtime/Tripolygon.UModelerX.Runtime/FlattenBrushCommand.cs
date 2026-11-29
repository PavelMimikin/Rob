using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

[Serializable]
public class FlattenBrushCommand : BrushCommand
{
	private Dictionary<int, Vector3> backupVerteices;

	public Plane Plane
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

	public FlattenBrushCommand()
	{
	}

	public FlattenBrushCommand(AnimationCurve fallOff)
	{
	}

	protected override bool ProcessBrush(EdMesh edMesh, int[] newVertices, float[] newStrengths)
	{
		return false;
	}
}
