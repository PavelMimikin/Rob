using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class EdMeshVertexSpatialMap
	{
		private readonly Dictionary<long, List<int>> _cells;

		private readonly Dictionary<int, Vector3> _positions;

		private readonly float _cellSize;

		private readonly float _epsilon;

		private readonly float _epsilonSq;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public int CellCount
		{
			get
			{
				return 0;
			}
		}

		public EdMeshVertexSpatialMap(float epsilon = 0.0001f)
		{
		}

		public EdMeshVertexSpatialMap(EdMesh edMesh, float epsilon = 0.0001f)
		{
		}

		public void BuildFromEdMesh(EdMesh edMesh)
		{
		}

		public void Add(int id, Vector3 position)
		{
		}

		public void Clear()
		{
		}

		public List<int> FindVertices(Vector3 position)
		{
			return null;
		}

		public int FindVertex(Vector3 position)
		{
			return 0;
		}

		public bool Contains(Vector3 position)
		{
			return false;
		}

		private long PosToKey(Vector3 pos)
		{
			return 0L;
		}

		private static long CoordsToKey(int x, int y, int z)
		{
			return 0L;
		}
	}
}
