using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.ClassicTriangulator
{
	public class BSPTree2DNode
	{
		private PlaneEx plane_;

		private List<Edge> coEdges_;

		public BSPTree2DNode negative;

		public BSPTree2DNode positive;

		public List<Edge> coedges
		{
			get
			{
				return null;
			}
		}

		public PlaneEx plane
		{
			get
			{
				return default(PlaneEx);
			}
			set
			{
			}
		}

		public void AddCoEdge(Edge edge)
		{
		}

		private void GetPositivePartitions(Edge edge, Partitions outPartitions)
		{
		}

		private void GetNegativePartitions(Edge edge, Partitions outPartitions)
		{
		}

		public void GetPartitions(Edge edge, Partitions outPartitions)
		{
		}

		public bool IsInside(Vector3 pos)
		{
			return false;
		}

		public EIntersection HasIntersection(Edge edge)
		{
			return EIntersection.None;
		}

		private void HandleCoEdge(Edge edge, Partitions outPartitions)
		{
		}
	}
}
