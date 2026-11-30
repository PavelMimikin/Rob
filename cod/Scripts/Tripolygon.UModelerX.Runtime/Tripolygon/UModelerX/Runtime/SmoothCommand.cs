using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class SmoothCommand : BrushCommand
	{
		public SmoothCommand()
		{
		}

		public SmoothCommand(AnimationCurve fallOff)
		{
		}

		protected override bool ProcessBrush(EdMesh edMesh, int[] newVertices, float[] newStrengths)
		{
			return false;
		}

		public static void SmoothVertex(int[] newVertices, float[] newStrengths, EdMesh edMesh)
		{
		}
	}
}
