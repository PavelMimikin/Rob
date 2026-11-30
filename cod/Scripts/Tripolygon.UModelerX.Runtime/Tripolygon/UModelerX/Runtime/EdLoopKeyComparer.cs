using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	public class EdLoopKeyComparer : IEqualityComparer<EdLoopKey>
	{
		public bool Equals(EdLoopKey a, EdLoopKey b)
		{
			return false;
		}

		public int GetHashCode(EdLoopKey edgeKey)
		{
			return 0;
		}
	}
}
