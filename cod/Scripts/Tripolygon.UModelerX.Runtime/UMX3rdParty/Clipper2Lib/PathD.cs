using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace UMX3rdParty.Clipper2Lib
{
	[NullableContext(1)]
	[Nullable(0)]
	public class PathD : List<PointD>
	{
		public PathD()
		{
		}

		public PathD(int capacity = 0)
		{
		}

		public PathD(IEnumerable<PointD> path)
		{
		}

		public string ToString(int precision = 2)
		{
			return null;
		}
	}
}
