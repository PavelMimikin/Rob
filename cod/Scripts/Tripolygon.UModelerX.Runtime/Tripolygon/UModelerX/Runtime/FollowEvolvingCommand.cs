using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class FollowEvolvingCommand : EdMeshShelfCommand, IEdMeshShelfExecutor
	{
		private int[] vertices;

		[field: SerializeField]
		public List<List<int>> NewFaces { get; set; }

		[field: SerializeField]
		public Vector3[] Path { get; set; }

		[field: SerializeField]
		public List<Vector3> ProfilePoisitons { get; set; }

		[field: SerializeField]
		public int[] KillVertexIDs { get; set; }

		public void CreateElement()
		{
		}

		public void InitailizeShelf()
		{
		}

		protected virtual void Initailize()
		{
		}

		public void KillElement()
		{
		}

		public void ModifyElement()
		{
		}

		public void ClearDirtyElement()
		{
		}

		private void UpdatePosition()
		{
		}

		private List<List<Vector3>> CalculateNewFaces()
		{
			return null;
		}

		public void Assign(List<Vector3> path)
		{
		}
	}
}
