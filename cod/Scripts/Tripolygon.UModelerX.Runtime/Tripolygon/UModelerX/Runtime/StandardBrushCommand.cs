using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class StandardBrushCommand : BrushCommand
	{
		[SerializeField]
		private float intensity;

		private Vector3[] VertexMoveScaleNormal;

		private Dictionary<int, Vector3> backupVerteices;

		public bool Inverse { get; set; }

		public Vector3 Normal { get; set; }

		public StandardBrushCommand(float intensity)
		{
		}

		protected override bool ProcessBrush(EdMesh edMesh, int[] newVertices, float[] newStrengths)
		{
			return false;
		}
	}
}
