using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class WeldCommand : EdMeshShelfCommand, IEdMeshShelfExecutor
	{
		[SerializeField]
		public int[] verticesIDs;

		public int[] weldedVerticesIDs;

		private HashSet<int> allRemoveEdgeIDs;

		private HashSet<int> allRemoveUVIDs;

		[TupleElementNames(new string[] { "vertices", "uvs" })]
		private List<ValueTuple<List<int>, List<int>>> faceVertexUVs;

		private List<List<int>> faceHolesVertices;

		private List<List<int>> edgesVertices;

		private Dictionary<int, int> VertexGroupID;

		private Dictionary<int, int> UVGroupID;

		private Dictionary<int, Vector3> VerticesPosition;

		private Dictionary<int, Vector2> UVs;

		private Dictionary<int, HashSet<int>> LinkedUVIDs;

		private Dictionary<int, int> uvVertexID;

		public Dictionary<int, Vector3> NewVertexPositions;

		public Dictionary<int, int> NewVertexIDs;

		public Dictionary<int, Vector2> NewUVs;

		[field: SerializeField]
		public float Distance { get; set; }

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

		private Vector3Int WorldToCell(Vector3 position)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3Int);
		}

		private void GetNeighborOffsets(List<Vector3Int> offsets)
		{
		}

		protected void CreateElement()
		{
		}

		public void Assign(IEnumerable<int> inVertexIDs, float inDistance)
		{
		}

		public void Assign(float inDistance)
		{
		}
	}
}
