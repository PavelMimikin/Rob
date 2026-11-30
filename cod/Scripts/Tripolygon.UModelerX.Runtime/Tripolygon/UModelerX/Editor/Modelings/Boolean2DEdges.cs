using System;
using System.Collections.Generic;
using Tripolygon.UModelerX.Runtime;
using UMX3rdParty.Clipper2Lib;

namespace Tripolygon.UModelerX.Editor.Modelings
{
	public class Boolean2DEdges
	{
		public PlaneEx CollectPlane;

		public AABB2D aabb;

		public Paths64 edgeFacePaths;

		public List<int> PlaneEdges;

		public Dictionary<int, int> mirrorVertexTrans;

		public HashSet<int> mirrorVertexIDs;

		public bool IsEdges
		{
			get
			{
				return false;
			}
		}

		public int GetMirrorVertex(EdMesh edMesh, int vertexID)
		{
			return 0;
		}

		private ValueTuple<int, int> GetNextEdge(EdMesh edMesh, int edgeID, int prevVertexID, HashSet<int> targetEdges)
		{
			return default(ValueTuple<int, int>);
		}

		public static bool CollectOnlyEdges(List<int> lineVertices, List<int> lineEdges, HashSet<int> targetEdges, EdMesh edMesh, int edgeID)
		{
			return false;
		}

		public static bool CollectOnlyEdgesVertices(List<int> lineVertices, HashSet<int> targetEdges, EdMesh edMesh, int edgeID, List<int> exceptEdges)
		{
			return false;
		}

		public bool CollectPlaneEdges(EdMesh edMesh, int EdgeID, PlaneEx collectPlane)
		{
			return false;
		}

		public bool IsIntersect(AABB2D aabb)
		{
			return false;
		}

		public List<Paths64> Intersect2D(List<Boolean2DFace> colliderFaces, out List<int> intersectFaces)
		{
			intersectFaces = null;
			return null;
		}
	}
}
