using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	public class PlaneExComparer : IEqualityComparer<PlaneEx>
	{
		public bool Equals(PlaneEx p1, PlaneEx p2)
		{
			return false;
		}

		public int GetHashCode(PlaneEx p)
		{
			return 0;
		}
	}
}
