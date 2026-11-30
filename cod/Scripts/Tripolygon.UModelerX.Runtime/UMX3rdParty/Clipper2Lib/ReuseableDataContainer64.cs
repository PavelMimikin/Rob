using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace UMX3rdParty.Clipper2Lib
{
	[NullableContext(1)]
	[Nullable(0)]
	public class ReuseableDataContainer64
	{
		internal readonly List<LocalMinima> _minimaList;

		internal readonly List<Vertex> _vertexList;

		public void Clear()
		{
		}

		public void AddPaths(Paths64 paths, PathType pt, bool isOpen)
		{
		}
	}
}
