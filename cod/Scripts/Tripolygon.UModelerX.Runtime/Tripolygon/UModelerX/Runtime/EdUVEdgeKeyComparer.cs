using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	public class EdUVEdgeKeyComparer : IEqualityComparer<EdUVEdgeKey>
	{
		public bool Equals(EdUVEdgeKey a, EdUVEdgeKey b)
		{
			return false;
		}

		public int GetHashCode(EdUVEdgeKey edgeKey)
		{
			return 0;
		}
	}
}
