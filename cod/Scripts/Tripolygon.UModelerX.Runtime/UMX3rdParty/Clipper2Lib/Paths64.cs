using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace UMX3rdParty.Clipper2Lib
{
	[NullableContext(1)]
	[Nullable(new byte[] { 0, 1 })]
	public class Paths64 : List<Path64>
	{
		public Paths64()
		{
		}

		public Paths64(int capacity = 0)
		{
		}

		public Paths64(IEnumerable<Path64> paths)
		{
		}

		public override string ToString()
		{
			return null;
		}
	}
}
