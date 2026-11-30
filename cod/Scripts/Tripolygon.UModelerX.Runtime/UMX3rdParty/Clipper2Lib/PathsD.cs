using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace UMX3rdParty.Clipper2Lib
{
	[NullableContext(1)]
	[Nullable(new byte[] { 0, 1 })]
	public class PathsD : List<PathD>
	{
		public PathsD()
		{
		}

		public PathsD(int capacity = 0)
		{
		}

		public PathsD(IEnumerable<PathD> paths)
		{
		}

		public string ToString(int precision = 2)
		{
			return null;
		}
	}
}
