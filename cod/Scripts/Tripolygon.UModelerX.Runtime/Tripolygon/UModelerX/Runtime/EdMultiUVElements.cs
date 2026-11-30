using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModelerX.Runtime
{
	public class EdMultiUVElements
	{
		public List<int> VertexIDs;

		[TupleElementNames(new string[] { "uvChannel", "uvIDs" })]
		public List<ValueTuple<int, List<int>>> MultiUVChannels;
	}
}
