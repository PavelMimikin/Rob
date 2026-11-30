using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.ClassicTriangulator
{
	[Serializable]
	public class Edge
	{
		public Vector3 p0;

		public Vector3 p1;

		public virtual Vector2 uv0
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector2);
			}
			set
			{
			}
		}

		public virtual Vector2 uv1
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector2);
			}
			set
			{
			}
		}

		public float length
		{
			get
			{
				return 0f;
			}
		}

		public Vector3 this[int index]
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
			set
			{
			}
		}

		public AABB aabb
		{
			get
			{
				return default(AABB);
			}
		}

		public void Swap<T>(ref T value0, ref T value1)
		{
		}

		public virtual bool ContainsUVs()
		{
			return false;
		}

		public Vector2 GetUV(int index)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public Edge()
		{
		}

		public Edge(Vector3 _p0, Vector3 _p1)
		{
		}

		public Edge(Edge edge)
		{
		}

		public Vector3 Get(int idx)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public bool FindClosestPos(Vector3 pos, out Vector3 closest_pos, out bool between_edge)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			closest_pos = default(Vector3);
			between_edge = default(bool);
			return false;
		}

		public EDistanceToEdgeDesc CalculateSquaredDistance(Vector3 pos, out float distance)
		{
			distance = default(float);
			return EDistanceToEdgeDesc.EdgeP0;
		}

		public EdgeProjectionResult FindProjectedEdges(Vector3 projected_dir)
		{
			return default(EdgeProjectionResult);
		}

		public Edge FindInterectedEdge(Edge e)
		{
			return null;
		}

		public List<Edge> SubtractEdge(Edge e)
		{
			return null;
		}

		public bool IsSameDir(Edge e)
		{
			return false;
		}

		public bool IsPoint()
		{
			return false;
		}

		public bool IsConnected(Edge edge)
		{
			return false;
		}

		public virtual Edge Invert()
		{
			return null;
		}

		public bool IsEquivalent(Edge rhs)
		{
			return false;
		}

		public bool Contains(Vector3 pos)
		{
			return false;
		}

		public virtual Edge Clone()
		{
			return null;
		}

		public Vector3 GetDir()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public Vector3 GetCenter()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public bool Raycast(Ray ray, out float t, float hit_width = 0.02f)
		{
			t = default(float);
			return false;
		}

		public bool RayHit(Vector3 origin, Vector3 dir, out float t, float hit_width = 0.02f)
		{
			t = default(float);
			return false;
		}
	}
}
