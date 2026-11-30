using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class UVPeltUnwrapper
	{
		public struct Properties
		{
			public int iterations;

			public float peltStrength;

			public float maxEdgeLength;

			public bool applyDistanceWeighting;

			public bool shouldInitCenter;

			public float boundarySprings;

			public bool allowIslandBoundaryMove;
		}

		private Dictionary<int, Vector2> boundaryUVs;

		private Dictionary<int, Vector2> originBoundaryUVs;

		private Dictionary<ValueTuple<int, int>, int> edgeCount;

		public Vector2 center;

		private Properties properties;

		public Vector2[] OriginalUVs;

		private Dictionary<int, Vector2> uvs;

		private HashSet<int> islandEdgeIDs;

		public UModelerXEditableMesh Modeler { get; set; }

		public int UVIslandID { get; set; }

		public int[] UVIDs { get; set; }

		public int UVChannel { get; set; }

		public Dictionary<int, Vector2> Result { get; set; }

		public EdMesh GetEdMesh()
		{
			return null;
		}

		public UVPeltUnwrapper(int uvIslandID, Properties properties)
		{
		}

		public void Execute()
		{
		}

		public void Iterate(Properties properties)
		{
		}

		private void FindBoundaryUVs()
		{
		}

		private int GetBoundaryUVs()
		{
			return 0;
		}

		private int Orientation(Vector2 p, Vector2 q, Vector2 r)
		{
			return 0;
		}

		private Vector2 CalculateCenter()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		private void InitUVs()
		{
		}

		private void UpdateBoundaryUVs()
		{
		}

		private void RelaxInnerVertices(ConcurrentDictionary<int, Vector2> uvsCopy, int step)
		{
		}
	}
}
