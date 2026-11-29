using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

[Serializable]
public class PinchBrushCommand : BrushCommand
{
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

	public PinchBrushCommand()
	{
	}

	public PinchBrushCommand(AnimationCurve fallOff)
	{
	}

	protected override bool ProcessBrush(EdMesh edMesh, int[] newVertices, float[] newStrengths)
	{
		return false;
	}
}
