using System.Collections.Generic;
using Tripolygon.UModelerX.Runtime;
using UMX3rdParty.Clipper2Lib;

namespace Tripolygon.UModelerX.Editor.Modelings
{
	public class Boolean2DFace
	{
		public HashSet<int> CollectVertices;

		public HashSet<int> CollectEdges;

		public HashSet<int> CollectLoops;

		public int faceID;

		public List<int> FaceHoleIDs;

		public AABB2D aabb;

		private Paths64 clipperPaths;

		public Paths64 ClipperPaths
		{
			get
			{
				return null;
			}
		}

		public Boolean2DFace(EdMesh edMesh, Boolean2DData boolean2DData, int faceID)
		{
		}

		public bool IsIntersect(AABB2D aabb)
		{
			return false;
		}

		public bool IsIntersect2D(Point64 point)
		{
			return false;
		}

		public bool IsIntersect2D(Boolean2DFace colliderFace)
		{
			return false;
		}

		public List<Paths64> Intersect2D(List<Boolean2DFace> colliderFaces, out List<int> intersectFaces)
		{
			intersectFaces = null;
			return null;
		}

		public List<Paths64> Intersect2D(Boolean2DEdges colliderEdges)
		{
			return null;
		}
	}
}
