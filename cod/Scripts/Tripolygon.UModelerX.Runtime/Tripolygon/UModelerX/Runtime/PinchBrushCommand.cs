using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class PinchBrushCommand : BrushCommand
	{
		public Plane Plane { get; set; }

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
}
