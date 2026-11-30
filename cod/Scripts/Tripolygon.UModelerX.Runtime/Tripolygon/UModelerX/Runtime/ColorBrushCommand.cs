using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class ColorBrushCommand : EdMeshShelfCommand, IEdMeshShelfExecutor
	{
		private Dictionary<int, Color> VertexIDs { get; set; }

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

		private void UpdateColor()
		{
		}

		public void Assign(IEnumerable<int> inNewVerticesID, Color inNewVerticesColor)
		{
		}

		public void Assign(IEnumerable<int> inNewVerticesID, IEnumerable<Color> inNewVerticesColor)
		{
		}
	}
}
