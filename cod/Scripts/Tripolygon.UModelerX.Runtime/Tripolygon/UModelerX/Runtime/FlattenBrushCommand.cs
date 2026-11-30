using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class FlattenBrushCommand : BrushCommand
	{
		private Dictionary<int, Vector3> backupVerteices;

		public Plane Plane { get; set; }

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
}
