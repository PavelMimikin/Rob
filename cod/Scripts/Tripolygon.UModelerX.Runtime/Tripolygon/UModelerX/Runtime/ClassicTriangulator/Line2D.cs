using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.ClassicTriangulator
{
	public class Line2D
	{
		private Vector2 normal_;

		private float distance_;

		public Vector2 normal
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

		public float distance
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public Line2D(Edge2D edge)
		{
		}

		public Line2D(Vector2 v0, Vector2 v1)
		{
		}

		public void Set(ref Vector2 v0, ref Vector2 v1)
		{
		}

		public HitResult Raycast(Ray ray)
		{
			return null;
		}

		public HitResult RayHit(Vector2 origin, Vector2 direction)
		{
			return null;
		}

		public float Distance(Vector2 pos)
		{
			return 0f;
		}

		public ESplitResult SplitEdge(PlaneEx plane, Edge edge, List<Edge> correspoinding_edges_to_this_line, out Edge outPositive, out Edge outNegative)
		{
			outPositive = null;
			outNegative = null;
			return ESplitResult.Cross;
		}

		public bool IsEquivalent(Line2D line)
		{
			return false;
		}

		public bool Intersect(Line2D line, out Vector2 intersection)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			intersection = default(Vector2);
			return false;
		}

		public Vector2 MirrorPos(Vector2 pos)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}
	}
}
