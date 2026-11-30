using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class RelaxCommand : BrushCommand
	{
		private Dictionary<int, Vector3> newVertexIDs;

		public RelaxCommand()
		{
		}

		public RelaxCommand(AnimationCurve fallOff)
		{
		}

		protected override bool ProcessBrush(EdMesh edMesh, int[] newVertices, float[] newStrengths)
		{
			return false;
		}
	}
}
