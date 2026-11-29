using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime;

public struct EdElemPoolIDMapper(Dictionary<int, int> inVertexIDMapper, Dictionary<int, int> inEdgeIDMapper, Dictionary<int, int> inLoopIDMapper, Dictionary<int, int> inFaceIDMapper, Dictionary<int, int> inFaceHoleIDMapper, Dictionary<int, int> inUVIDMapper)
{
	public readonly Dictionary<int, int> VertexIDMapper = null;

	public readonly Dictionary<int, int> EdgeIDMapper = null;

	public readonly Dictionary<int, int> LoopIDMapper = null;

	public readonly Dictionary<int, int> FaceIDMapper = null;

	public readonly Dictionary<int, int> FaceHoleIDMapper = null;

	public readonly Dictionary<int, int> UVIDMapper = null;
}
