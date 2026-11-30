using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime.ClassicTriangulator
{
	public class EdgeEqualityComparer : IEqualityComparer<Edge>
	{
		public bool Equals(Edge x, Edge y)
		{
			return false;
		}

		public int GetHashCode(Edge obj)
		{
			return 0;
		}
	}
}
