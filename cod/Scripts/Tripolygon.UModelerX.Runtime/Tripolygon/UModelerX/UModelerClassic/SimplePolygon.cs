using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine.Serialization;

namespace Tripolygon.UModelerX.UModelerClassic
{
	[Serializable]
	public class SimplePolygon
	{
		public enum EPolygonPrivateFlag
		{
			Open = 1,
			Convexhull = 2,
			HasHoles = 4,
			NonplanarQuad = 8
		}

		public List<Vertex> vertices_;

		public List<IndexPair> edges_;

		[FormerlySerializedAs("uv_params_")]
		public UVParameter uvParams_;

		public PlaneEx plane_;

		[FormerlySerializedAs("mat_id_")]
		public int matID_;

		public EPolygonFlag flags_;

		public ulong instanceID_;

		public ulong groupID;

		public int GetEdgeCount()
		{
			return 0;
		}

		public SimplePolygon(BinaryReader binaryReader)
		{
		}

		private void Read(BinaryReader binaryReader)
		{
		}

		public bool IsOpen()
		{
			return false;
		}

		public List<IndexPair> FindNextEdges(IndexPair e)
		{
			return null;
		}

		public List<IndexPair> FindPrevEdges(IndexPair e)
		{
			return null;
		}

		public static List<Vertex> RemoveLinkVertices(List<Vertex> loop)
		{
			return null;
		}

		public bool IsCCW(List<Vertex> loop, PlaneEx plane)
		{
			return false;
		}

		public bool IsConvexhull(List<Vertex> vertices, PlaneEx plane)
		{
			return false;
		}

		public bool IsTriangle()
		{
			return false;
		}

		public bool IsQuad()
		{
			return false;
		}
	}
}
