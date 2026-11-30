using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class MoveBrushCommand : BrushCommand
	{
		private Vector3 translate;

		public MoveBrushCommand()
		{
		}

		public MoveBrushCommand(AnimationCurve fallOff)
		{
		}

		protected override bool ProcessBrush(EdMesh edMesh, int[] newVertices, float[] newStrengths)
		{
			return false;
		}

		public void Translation(Vector3 translate)
		{
		}
	}
}
