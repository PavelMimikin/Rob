using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.ClassicTriangulator
{
	public class BSPTree2D
	{
		private BSPTree2DNode root_;

		private PlaneEx plane_;

		public void Build(List<Vector2> points, PlaneEx plane)
		{
		}

		private BSPTree2DNode Build(List<Edge> edges)
		{
			return null;
		}

		public bool IsInside(Edge edge)
		{
			return false;
		}

		public bool IsInside(Vector3 pos)
		{
			return false;
		}

		public EIntersection HasIntersection(Edge edge)
		{
			return EIntersection.None;
		}

		public static ESplitResult SplitEdge(PlaneEx plane, Edge edge, List<Edge> correspoinding_edges_to_this_line, out Edge outPositive, out Edge outNegative)
		{
			outPositive = null;
			outNegative = null;
			return ESplitResult.Cross;
		}

		public Partitions GetPartitions(Edge edge)
		{
			return null;
		}
	}
}
