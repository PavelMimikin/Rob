using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace UMX3rdParty.Clipper2Lib
{
	[NullableContext(1)]
	[Nullable(0)]
	public class Path64 : List<Point64>
	{
		public Path64()
		{
		}

		public Path64(int capacity = 0)
		{
		}

		public Path64(IEnumerable<Point64> path)
		{
		}

		public override string ToString()
		{
			return null;
		}
	}
}
