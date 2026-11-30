using System;
using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class PartialEdFaceTriangulationHintPool : PartialPool
	{
		public List<EdFaceTriangulationHint> triangulationHints;
	}
}
