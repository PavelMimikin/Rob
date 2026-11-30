using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class BrushCommand : EdMeshShelfCommand, IEdMeshShelfExecutor
	{
		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		public int[] NewVertexIDs { get; set; }

		public float[] NewStrengths { get; set; }

		void IEdMeshShelfExecutor.InitailizeShelf()
		{
		}

		void IEdMeshShelfExecutor.KillElement()
		{
		}

		void IEdMeshShelfExecutor.CreateElement()
		{
		}

		void IEdMeshShelfExecutor.ModifyElement()
		{
		}

		private void UpdateBrush()
		{
		}

		protected virtual bool ProcessBrush(EdMesh edMesh, int[] newVertices, float[] newStrengths)
		{
			return false;
		}

		public BrushCommand()
		{
		}

		public BrushCommand(int[] inNewVertexIDs, float[] inNewStrength, AnimationCurve fallOff)
		{
		}

		public void Assign(int[] inNewVertexIDs, float[] inNewStrength, AnimationCurve fallOff)
		{
		}
	}
}
