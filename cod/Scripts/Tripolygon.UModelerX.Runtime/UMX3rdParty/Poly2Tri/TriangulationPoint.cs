using System.Collections.Generic;

namespace UMX3rdParty.Poly2Tri
{
	public class TriangulationPoint
	{
		public double X;

		public double Y;

		public List<DTSweepConstraint> Edges { get; private set; }

		public float Xf
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float Yf
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public int id { get; set; }

		public bool HasEdges
		{
			get
			{
				return false;
			}
		}

		public TriangulationPoint(double x, double y)
		{
		}

		public TriangulationPoint(double x, double y, int inID)
		{
		}

		public override string ToString()
		{
			return null;
		}

		public void AddEdge(DTSweepConstraint e)
		{
		}
	}
}
