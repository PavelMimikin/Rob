using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime;

public class EdMultiUVElements
{
	public List<int> VertexIDs;

	public List<(int uvChannel, List<int> uvIDs)> MultiUVChannels;
}
