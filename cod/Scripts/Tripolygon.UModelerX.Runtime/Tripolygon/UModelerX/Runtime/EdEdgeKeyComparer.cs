using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	public class EdEdgeKeyComparer : IEqualityComparer<EdEdgeKey>
	{
		public bool Equals(EdEdgeKey a, EdEdgeKey b)
		{
			return false;
		}

		public int GetHashCode(EdEdgeKey edgeKey)
		{
			return 0;
		}
	}
}
